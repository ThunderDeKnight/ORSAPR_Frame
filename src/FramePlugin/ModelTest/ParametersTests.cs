using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Model;

namespace ModelTest
{
    /// <summary>
    /// Содержит модульные тесты класса Parameters.
    /// </summary>
    [TestClass]
    public class ParametersTests
    {
        /// <summary>
        /// Проверяет начальные значения параметров.
        /// </summary>
        [TestMethod]
        public void Constructor_SetsDefaultValues()
        {
            Parameters parameters = new Parameters();

            Assert.AreEqual(150.0, parameters.FrameWidth);
            Assert.AreEqual(200.0, parameters.FrameHeight);
            Assert.AreEqual(15.0, parameters.BorderWidth);
            Assert.AreEqual(30.0, parameters.FrameThickness);
            Assert.AreEqual(15.0, parameters.StandAngle);
        }

        /// <summary>
        /// Проверяет возможность изменения пользовательских параметров.
        /// </summary>
        [TestMethod]
        public void Properties_StoreAssignedValues()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 300.0,
                FrameHeight = 400.0,
                BorderWidth = 25.0,
                FrameThickness = 20.0,
                StandAngle = 30.0
            };

            Assert.AreEqual(300.0, parameters.FrameWidth);
            Assert.AreEqual(400.0, parameters.FrameHeight);
            Assert.AreEqual(25.0, parameters.BorderWidth);
            Assert.AreEqual(20.0, parameters.FrameThickness);
            Assert.AreEqual(30.0, parameters.StandAngle);
        }

        /// <summary>
        /// Проверяет правильность вычисления геометрических параметров подставки.
        /// </summary>
        [TestMethod]
        public void ComputedProperties_ReturnCorrectValues()
        {
            Parameters parameters = new Parameters();

            Assert.AreEqual(3.0, parameters.BackWallThickness);
            Assert.AreEqual(100.0, parameters.StandHeight);
            Assert.AreEqual(30.0, parameters.StandWidth);

            double expectedLength =
                100.0 * System.Math.Tan(15.0 * System.Math.PI / 180.0);

            Assert.AreEqual(
                expectedLength,
                parameters.StandLength,
                0.000001);
        }

        /// <summary>
        /// Проверяет вычисление максимальной ширины окантовки.
        /// </summary>
        [TestMethod]
        public void MaxBorderWidth_ReturnsSmallerLimit()
        {
            Parameters parameters = new Parameters();

            parameters.FrameWidth = 150.0;
            parameters.FrameHeight = 200.0;

            Assert.AreEqual(30.0, parameters.MaxBorderWidth);

            parameters.FrameWidth = 300.0;
            parameters.FrameHeight = 160.0;

            Assert.AreEqual(35.0, parameters.MaxBorderWidth);
        }

        /// <summary>
        /// Проверяет успешную валидацию параметров по умолчанию.
        /// </summary>
        [TestMethod]
        public void Validate_ReturnsEmptyString_WhenParametersAreValid()
        {
            Parameters parameters = new Parameters();

            string errors = parameters.Validate();

            Assert.AreEqual(string.Empty, errors);
        }

        /// <summary>
        /// Проверяет принятие граничных минимальных и максимальных значений.
        /// </summary>
        [TestMethod]
        public void Validate_AcceptsBoundaryValues()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 120.0,
                FrameHeight = 120.0,
                BorderWidth = 15.0,
                FrameThickness = 10.0,
                StandAngle = 10.0
            };

            Assert.AreEqual(string.Empty, parameters.Validate());

            parameters.FrameWidth = 600.0;
            parameters.FrameHeight = 800.0;
            parameters.BorderWidth = 255.0;
            parameters.FrameThickness = 40.0;
            parameters.StandAngle = 40.0;

            Assert.AreEqual(string.Empty, parameters.Validate());
        }

        /// <summary>
        /// Проверяет обнаружение значений за минимальными и максимальными границами.
        /// </summary>
        [TestMethod]
        public void Validate_DetectsValuesOutsideRanges()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 119.0,
                FrameHeight = 801.0,
                BorderWidth = 14.0,
                FrameThickness = 9.0,
                StandAngle = 41.0
            };

            string errors = parameters.Validate();

            StringAssert.Contains(errors, "L1");
            StringAssert.Contains(errors, "H1");
            StringAssert.Contains(errors, "W");
            StringAssert.Contains(errors, "Толщина рамки");
            StringAssert.Contains(errors, "Угол наклона");

            parameters.FrameWidth = 601.0;
            parameters.FrameHeight = 119.0;
            parameters.FrameThickness = 41.0;
            parameters.StandAngle = 9.0;

            errors = parameters.Validate();

            StringAssert.Contains(errors, "L1");
            StringAssert.Contains(errors, "H1");
            StringAssert.Contains(errors, "Толщина рамки");
            StringAssert.Contains(errors, "Угол наклона");
        }

        /// <summary>
        /// Проверяет обнаружение некорректных значений NaN.
        /// </summary>
        [TestMethod]
        public void Validate_RejectsNaNValues()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = double.NaN,
                FrameHeight = double.NaN,
                BorderWidth = double.NaN,
                FrameThickness = double.NaN,
                StandAngle = double.NaN
            };

            string errors = parameters.Validate();

            StringAssert.Contains(errors, "L1");
            StringAssert.Contains(errors, "H1");
            StringAssert.Contains(errors, "W");
            StringAssert.Contains(errors, "Толщина рамки");
            StringAssert.Contains(errors, "Угол наклона");
        }

        /// <summary>
        /// Проверяет обнаружение бесконечных числовых значений.
        /// </summary>
        [TestMethod]
        public void Validate_RejectsInfinityValues()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = double.PositiveInfinity,
                FrameHeight = double.PositiveInfinity,
                BorderWidth = double.PositiveInfinity,
                FrameThickness = double.PositiveInfinity,
                StandAngle = double.PositiveInfinity
            };

            string errors = parameters.Validate();

            StringAssert.Contains(errors, "L1");
            StringAssert.Contains(errors, "H1");
            StringAssert.Contains(errors, "W");
            StringAssert.Contains(errors, "Толщина рамки");
            StringAssert.Contains(errors, "Угол наклона");
        }

        /// <summary>
        /// Проверяет ошибку при превышении максимально допустимой ширины окантовки.
        /// </summary>
        [TestMethod]
        public void Validate_RejectsBorderWidthAboveMaximum()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 150.0,
                FrameHeight = 200.0,
                BorderWidth = 31.0
            };

            string errors = parameters.Validate();

            StringAssert.Contains(errors, "максимально допустимое значение");
        }

        /// <summary>
        /// Проверяет принятие ширины окантовки, равной максимально допустимой.
        /// </summary>
        [TestMethod]
        public void Validate_AcceptsBorderWidthEqualMaximum()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 150.0,
                FrameHeight = 200.0,
                BorderWidth = 30.0
            };

            Assert.AreEqual(string.Empty, parameters.Validate());
        }

        /// <summary>
        /// Проверяет пропуск проверки верхней границы окантовки,
        /// если габариты рамки некорректны.
        /// </summary>
        [TestMethod]
        public void Validate_SkipsBorderMaximumCheck_WhenFrameDimensionsAreInvalid()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 119.0,
                FrameHeight = 200.0,
                BorderWidth = 50.0
            };

            string errors = parameters.Validate();

            StringAssert.Contains(errors, "L1");
            Assert.IsFalse(
                errors.Contains("максимально допустимое значение"));

            parameters.FrameWidth = 150.0;
            parameters.FrameHeight = 119.0;
            parameters.BorderWidth = 50.0;

            errors = parameters.Validate();

            StringAssert.Contains(errors, "H1");
            Assert.IsFalse(
                errors.Contains("максимально допустимое значение"));
        }
    }
}
