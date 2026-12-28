namespace Wrapper
{
    using Inventor;
    using System;
    using System.Reflection;
    using System.Runtime.InteropServices;

    /// <summary>
    /// Предоставляет методы взаимодействия с Autodesk Inventor API.
    /// </summary>
    internal class InventorWrapper
    {
        //TODO: XML-comments +
        /// <summary>
        /// Коэффициент преобразования миллиметров 
        /// во внутренние единицы Inventor (сантиметры).
        /// </summary>
        private const double MillimetersPerCentimeter = 10.0;

        /// <summary>
        /// Ссылка на экземпляр приложения Autodesk Inventor.
        /// </summary>
        private Inventor.Application _inventorApp;

        /// <summary>
        /// Ссылка на текущий рабочий документ детали.
        /// </summary>
        private PartDocument _document;

        /// <summary>
        /// Определение компонента детали, 
        /// предоставляющее доступ к конструктивным элементам.
        /// </summary>
        private PartComponentDefinition _partDef;

        /// <summary>
        /// Ссылка на текущий активный эскиз детали.
        /// </summary>
        private PlanarSketch _activeSketch;

        /// <summary>
        /// Получает запущенный COM-объект по его программному идентификатору.
        /// </summary>
        /// <param name="programId">Программный идентификатор COM-объекта.</param>
        /// <returns>Ссылка на запущенный COM-объект.</returns>
        private static object GetRunningComObject(string programId)
        {
            Type comType = Type.GetTypeFromProgID(programId);

            if (comType == null)
            {
                throw new InvalidOperationException(
                    "Не удалось определить COM-класс: " + programId);
            }

            Guid classId = comType.GUID;

            GetActiveObjectNative(
                ref classId,
                IntPtr.Zero,
                out object activeObject);

            return activeObject;
        }

        /// <summary>
        /// Получает указатель на зарегистрированный запущенный COM-объект
        /// с помощью системной библиотеки OLE Automation.
        /// </summary>
        /// <param name="classId">Идентификатор COM-класса.</param>
        /// <param name="reserved">Зарезервированный параметр.</param>
        /// <param name="activeObject">Полученный COM-объект.</param>
        [DllImport(
            "oleaut32.dll",
            EntryPoint = "GetActiveObject",
            PreserveSig = false)]
        private static extern void GetActiveObjectNative(
            ref Guid classId,
            IntPtr reserved,
            [MarshalAs(UnmanagedType.IUnknown)] out object activeObject);

        /// <summary>
        /// Запускает Autodesk Inventor или подключается
        /// к уже запущенному приложению и создает новый документ детали.
        /// </summary>
        public void OpenCAD()
        {
            try
            {
                try
                {
                    _inventorApp = (Inventor.Application)GetRunningComObject(
                        "Inventor.Application");
                }
                catch (COMException)
                {
                    Type inventorType = Type.GetTypeFromProgID(
                        "Inventor.Application");

                    if (inventorType == null)
                    {
                        throw new InvalidOperationException(
                            "Autodesk Inventor не найден на компьютере.");
                    }

                    _inventorApp = (Inventor.Application)Activator.CreateInstance(
                        inventorType);
                }

                _inventorApp.Visible = true;

                string templatePath = _inventorApp.FileManager.GetTemplateFile(
                    DocumentTypeEnum.kPartDocumentObject);

                _document = (PartDocument)_inventorApp.Documents.Add(
                    DocumentTypeEnum.kPartDocumentObject,
                    templatePath,
                    true);

                _partDef = _document.ComponentDefinition;
            }
            catch (COMException exception)
            {
                throw new InvalidOperationException(
                    "Не удалось подключиться к Autodesk Inventor.",
                    exception);
            }
        }


        /// <summary>
        /// Закрывает текущий документ детали без сохранения изменений.
        /// Ссылки на закрытый документ и его компоненты очищаются.
        /// </summary>
        public void CloseCurrentDocument()
        {
            if (_document == null)
            {
                return;
            }

            // Сохраняем ссылку на документ перед закрытием.
            PartDocument document = _document;

            // Закрываем документ без сохранения.
            document.Close(true);

            // Освобождаем ссылки на объекты закрытого документа.
            _activeSketch = null;
            _partDef = null;
            _document = null;
        }


        /// <summary>
        /// Создает эскиз на указанной рабочей плоскости.
        /// Сохраняет созданный эскиз для дальнейшей работы.
        /// </summary>
        /// <param name="workPlane">Рабочая плоскость эскиза.</param>
        /// <returns>Созданный эскиз.</returns>
        public PlanarSketch CreateSketch(WorkPlane workPlane)
        {
            EnsureDocumentIsReady();

            if (workPlane == null)
            {
                throw new ArgumentNullException(nameof(workPlane));
            }

            _activeSketch = _partDef.Sketches.Add(workPlane, false);

            return _activeSketch;
        }

        /// <summary>
        /// Создает прямоугольник на активном эскизе.
        /// Ширина и высота задаются в миллиметрах.
        /// </summary>
        /// <param name="startPoint">Начальная точка прямоугольника.</param>
        /// <param name="width">Ширина прямоугольника в миллиметрах.</param>
        /// <param name="height">Высота прямоугольника в миллиметрах.</param>
        public void CreateRectangle(
            Point2d startPoint,
            double width,
            double height)
        {
            EnsureSketchIsReady();

            if (startPoint == null)
            {
                throw new ArgumentNullException(nameof(startPoint));
            }

            if (width <= 0.0 || height <= 0.0)
            {
                throw new ArgumentException(
                    "Ширина и высота прямоугольника должны быть положительными.");
            }

            Point2d endPoint = _inventorApp.TransientGeometry.CreatePoint2d(
                startPoint.X + width / MillimetersPerCentimeter,
                startPoint.Y + height / MillimetersPerCentimeter);

            _activeSketch.SketchLines.AddAsTwoPointRectangle(
                startPoint,
                endPoint);
        }

        /// <summary>
        /// Создает линию на активном эскизе между двумя точками.
        /// Координаты точек задаются во внутренних единицах Inventor.
        /// </summary>
        /// <param name="startPoint">Начальная точка линии.</param>
        /// <param name="endPoint">Конечная точка линии.</param>
        public void CreateLine(Point2d startPoint, Point2d endPoint)
        {
            EnsureSketchIsReady();

            if (startPoint == null)
            {
                throw new ArgumentNullException(nameof(startPoint));
            }

            if (endPoint == null)
            {
                throw new ArgumentNullException(nameof(endPoint));
            }

            _activeSketch.SketchLines.AddByTwoPoints(
                startPoint,
                endPoint);
        }


        /// <summary>
        /// Создает точку на активном эскизе по координатам в миллиметрах.
        /// </summary>
        /// <param name="x">Координата X в миллиметрах.</param>
        /// <param name="y">Координата Y в миллиметрах.</param>
        /// <returns>Созданная точка эскиза.</returns>
        internal SketchPoint CreateSketchPoint(double x, double y)
        {
            EnsureSketchIsReady();

            Point2d point = _inventorApp.TransientGeometry.CreatePoint2d(
                x / MillimetersPerCentimeter,
                y / MillimetersPerCentimeter);

            return _activeSketch.SketchPoints.Add(point, false);
        }

        /// <summary>
        /// Создает линию между двумя существующими точками эскиза.
        /// Использует общие вершины для формирования замкнутых профилей.
        /// </summary>
        /// <param name="startPoint">Начальная точка.</param>
        /// <param name="endPoint">Конечная точка.</param>
        internal void CreateLine(
            SketchPoint startPoint,
            SketchPoint endPoint)
        {
            EnsureSketchIsReady();

            if (startPoint == null || endPoint == null)
            {
                throw new ArgumentNullException(
                    "Точки линии не должны быть null.");
            }

            _activeSketch.SketchLines.AddByTwoPoints(
                startPoint,
                endPoint);
        }


        /// <summary>
        /// Выдавливает профиль активного эскиза на заданное расстояние.
        /// Расстояние задается в миллиметрах.
        /// </summary>
        /// <param name="distance">Расстояние выдавливания в миллиметрах.</param>
        /// <param name="direction">Направление выдавливания.</param>
        public void ExtrudeSketch(
            double distance,
            PartFeatureExtentDirectionEnum direction)
        {
            EnsureSketchIsReady();

            if (distance <= 0.0 ||
                double.IsNaN(distance) ||
                double.IsInfinity(distance))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(distance),
                    "Расстояние выдавливания должно быть положительным.");
            }

            Profile profile = _activeSketch.Profiles.AddForSolid();

            ExtrudeFeatures extrudeFeatures =
                _partDef.Features.ExtrudeFeatures;

            ExtrudeDefinition extrudeDefinition =
                extrudeFeatures.CreateExtrudeDefinition(
                    profile,
                    PartFeatureOperationEnum.kNewBodyOperation);

            extrudeDefinition.SetDistanceExtent(
                distance / MillimetersPerCentimeter,
                direction);

            extrudeFeatures.Add(extrudeDefinition);

            _activeSketch = null;
        }

        /// <summary>
        /// Проверяет, инициализированы ли приложение Inventor,
        /// документ детали и компонентное определение.
        /// </summary>
        private void EnsureDocumentIsReady()
        {
            if (_inventorApp == null ||
                _document == null ||
                _partDef == null)
            {
                throw new InvalidOperationException(
                    "Сначала необходимо вызвать OpenCAD().");
            }
        }

        /// <summary>
        /// Проверяет, существует ли активный эскиз.
        /// </summary>
        private void EnsureSketchIsReady()
        {
            EnsureDocumentIsReady();

            if (_activeSketch == null)
            {
                throw new InvalidOperationException(
                    "Сначала необходимо создать эскиз.");
            }
        }

        /// <summary>
        /// Возвращает базовую рабочую плоскость XY.
        /// Используется строителем модели.
        /// </summary>
        internal WorkPlane GetBaseWorkPlane()
        {
            EnsureDocumentIsReady();

            return _partDef.WorkPlanes[3];
        }

        /// <summary>
        /// Возвращает базовую рабочую плоскость YZ.
        /// Используется для построения бокового профиля подставки.
        /// </summary>
        /// <returns>Рабочая плоскость YZ.</returns>
        internal WorkPlane GetSideWorkPlane()
        {
            EnsureDocumentIsReady();

            return _partDef.WorkPlanes[1];
        }

        /// <summary>
        /// Создает точку для эскиза по координатам в миллиметрах.
        /// Выполняет преобразование координат во внутренние единицы Inventor.
        /// </summary>
        /// <param name="x">Координата X в миллиметрах.</param>
        /// <param name="y">Координата Y в миллиметрах.</param>
        /// <returns>Созданная точка.</returns>
        internal Point2d CreatePoint2d(double x, double y)
        {
            EnsureDocumentIsReady();

            return _inventorApp.TransientGeometry.CreatePoint2d(
                x / MillimetersPerCentimeter,
                y / MillimetersPerCentimeter);
        }
    }
}