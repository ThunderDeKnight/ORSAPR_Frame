
namespace Wrapper
{
    using System;
    using Inventor;
    using FrameParameters = Model.Parameters;

    /// <summary>
    /// Отвечает за последовательное построение трехмерной модели рамки.
    /// </summary>
    public class FrameBuilder
    {
        //TODO: XML-comments
        private readonly InventorWrapper _wrapper;

        /// <summary>
        /// Инициализирует строитель модели и создает обертку Inventor.
        /// </summary>
        public FrameBuilder()
        {
            _wrapper = new InventorWrapper();
        }

        /// <summary>
        /// Запускает общий процесс построения рамки.
        /// </summary>
        /// <param name="parameters">Геометрические параметры рамки.</param>
        public void Build(FrameParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            string errors = parameters.Validate();

            if (!string.IsNullOrEmpty(errors))
            {
                throw new ArgumentException(errors, nameof(parameters));
            }

            _wrapper.OpenCAD();

            BuildBackWall(parameters);
            BuildFrame(parameters);
            if (parameters.HasStand)
            {
                BuildStand(parameters);
            }
        }


        /// <summary>
        /// Закрывает текущий документ Inventor без сохранения.
        /// Используется при нагрузочном тестировании для освобождения документов.
        /// </summary>
        public void CloseCurrentDocument()
        {
            _wrapper.CloseCurrentDocument();
        }


        /// <summary>
        /// Строит заднюю стенку рамки.
        /// </summary>
        /// <param name="parameters">Геометрические параметры рамки.</param>
        private void BuildBackWall(FrameParameters parameters)
        {
            _wrapper.CreateSketch(_wrapper.GetBaseWorkPlane());

            Point2d startPoint = _wrapper.CreatePoint2d(
                -parameters.FrameWidth / 2.0,
                -parameters.FrameHeight / 2.0);

            _wrapper.CreateRectangle(
                startPoint,
                parameters.FrameWidth,
                parameters.FrameHeight);

            _wrapper.ExtrudeSketch(
                parameters.BackWallThickness,
                PartFeatureExtentDirectionEnum.kNegativeExtentDirection);
        }

        /// <summary>
        /// Строит багет рамки с внутренним проемом.
        /// </summary>
        /// <param name="parameters">Геометрические параметры рамки.</param>
        private void BuildFrame(FrameParameters parameters)
        {
            _wrapper.CreateSketch(_wrapper.GetBaseWorkPlane());

            Point2d outerStartPoint = _wrapper.CreatePoint2d(
                -parameters.FrameWidth / 2.0,
                -parameters.FrameHeight / 2.0);

            _wrapper.CreateRectangle(
                outerStartPoint,
                parameters.FrameWidth,
                parameters.FrameHeight);

            Point2d innerStartPoint = _wrapper.CreatePoint2d(
                -parameters.FrameWidth / 2.0 + parameters.BorderWidth,
                -parameters.FrameHeight / 2.0 + parameters.BorderWidth);

            double innerWidth =
                parameters.FrameWidth - 2.0 * parameters.BorderWidth;

            double innerHeight =
                parameters.FrameHeight - 2.0 * parameters.BorderWidth;

            _wrapper.CreateRectangle(
                innerStartPoint,
                innerWidth,
                innerHeight);

            _wrapper.ExtrudeSketch(
                parameters.FrameThickness,
                PartFeatureExtentDirectionEnum.kPositiveExtentDirection);
        }


        /// <summary>
        /// Строит треугольную опорную подставку.
        /// Использует высоту и длину подставки из Parameters.
        /// </summary>
        /// <param name="parameters">Геометрические параметры рамки.</param>
        private void BuildStand(FrameParameters parameters)
        {
            _wrapper.CreateSketch(_wrapper.GetSideWorkPlane());

            double bottomPosition = -parameters.FrameHeight / 2.0;
            double backPosition = -parameters.BackWallThickness;

            // Создаем три общие точки треугольника.
            SketchPoint lowerPoint = _wrapper.CreateSketchPoint(
                bottomPosition,
                backPosition);

            SketchPoint upperPoint = _wrapper.CreateSketchPoint(
                bottomPosition + parameters.StandHeight,
                backPosition);

            SketchPoint supportPoint = _wrapper.CreateSketchPoint(
                bottomPosition,
                backPosition - parameters.StandLength);

            // Создаем три линии, используя общие точки.
            _wrapper.CreateLine(lowerPoint, upperPoint);
            _wrapper.CreateLine(upperPoint, supportPoint);
            _wrapper.CreateLine(supportPoint, lowerPoint);

            // Выдавливаем подставку симметрично относительно плоскости эскиза.
            _wrapper.ExtrudeSketch(
                parameters.StandWidth / 2.0,
                PartFeatureExtentDirectionEnum.kSymmetricExtentDirection);
        }

    }
}
