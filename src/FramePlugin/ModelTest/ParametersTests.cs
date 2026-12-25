
using Model;
using NUnit.Framework;
using System;

namespace ModelTest
{
    /// <summary>
    /// Содержит модульные тесты класса Parameters.
    /// </summary>
    [TestFixture]
    public class ParametersTests
    {
        /// <summary>
        /// Проверяет начальные значения параметров.
        /// </summary>
        [Test]
        public void Constructor_SetsDefaultValues()
        {
            Parameters parameters = new Parameters();

            Assert.That(parameters.FrameWidth, Is.EqualTo(150.0));
            Assert.That(parameters.FrameHeight, Is.EqualTo(200.0));
            Assert.That(parameters.BorderWidth, Is.EqualTo(15.0));
            Assert.That(parameters.FrameThickness, Is.EqualTo(30.0));
            Assert.That(parameters.StandAngle, Is.EqualTo(15.0));

            Assert.That(parameters.HasStand, Is.True);
        }

        /// <summary>
        /// Проверяет возможность изменения пользовательских параметров.
        /// </summary>
        [Test]
        public void Properties_StoreAssignedValues()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 300.0,
                FrameHeight = 400.0,
                BorderWidth = 25.0,
                FrameThickness = 20.0,
                StandAngle = 30.0,
                HasStand = false
            };

            Assert.That(parameters.FrameWidth, Is.EqualTo(300.0));
            Assert.That(parameters.FrameHeight, Is.EqualTo(400.0));
            Assert.That(parameters.BorderWidth, Is.EqualTo(25.0));
            Assert.That(parameters.FrameThickness, Is.EqualTo(20.0));
            Assert.That(parameters.StandAngle, Is.EqualTo(30.0));

            Assert.That(parameters.HasStand, Is.False);
        }

        /// <summary>
        /// Проверяет возможность включения и отключения подставки.
        /// </summary>
        [Test]
        public void HasStand_CanBeEnabledAndDisabled()
        {
            Parameters parameters = new Parameters();

            Assert.That(parameters.HasStand, Is.True);

            parameters.HasStand = false;

            Assert.That(parameters.HasStand, Is.False);

            parameters.HasStand = true;

            Assert.That(parameters.HasStand, Is.True);
        }

        /// <summary>
        /// Проверяет правильность вычисления геометрических параметров подставки.
        /// </summary>
        [Test]
        public void ComputedProperties_ReturnCorrectValues()
        {
            Parameters parameters = new Parameters();

            Assert.That(parameters.BackWallThickness, Is.EqualTo(3.0));
            Assert.That(parameters.StandHeight, Is.EqualTo(100.0));
            Assert.That(parameters.StandWidth, Is.EqualTo(30.0));

            double expectedLength =
                100.0 * Math.Tan(15.0 * Math.PI / 180.0);

            Assert.That(
                parameters.StandLength,
                Is.EqualTo(expectedLength).Within(0.000001));
        }

        /// <summary>
        /// Проверяет вычисление максимальной ширины окантовки.
        /// </summary>
        [Test]
        public void MaxBorderWidth_ReturnsSmallerLimit()
        {
            Parameters parameters = new Parameters();

            parameters.FrameWidth = 150.0;
            parameters.FrameHeight = 200.0;

            Assert.That(parameters.MaxBorderWidth, Is.EqualTo(30.0));

            parameters.FrameWidth = 300.0;
            parameters.FrameHeight = 160.0;

            Assert.That(parameters.MaxBorderWidth, Is.EqualTo(35.0));
        }

        /// <summary>
        /// Проверяет успешную валидацию параметров по умолчанию.
        /// </summary>
        [Test]
        public void Validate_ReturnsEmptyString_WhenParametersAreValid()
        {
            Parameters parameters = new Parameters();

            string errors = parameters.Validate();

            Assert.That(errors, Is.Empty);
        }

        /// <summary>
        /// Проверяет принятие граничных минимальных и максимальных значений.
        /// </summary>
        [Test]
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

            Assert.That(parameters.Validate(), Is.Empty);

            parameters.FrameWidth = 600.0;
            parameters.FrameHeight = 800.0;
            parameters.BorderWidth = 255.0;
            parameters.FrameThickness = 40.0;
            parameters.StandAngle = 40.0;

            Assert.That(parameters.Validate(), Is.Empty);
        }

        /// <summary>
        /// Проверяет обнаружение значений за минимальными и максимальными границами.
        /// </summary>
        [Test]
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

            Assert.That(errors, Does.Contain("L1"));
            Assert.That(errors, Does.Contain("H1"));
            Assert.That(errors, Does.Contain("W"));
            Assert.That(errors, Does.Contain("Толщина рамки"));
            Assert.That(errors, Does.Contain("Угол наклона"));

            parameters.FrameWidth = 601.0;
            parameters.FrameHeight = 119.0;
            parameters.FrameThickness = 41.0;
            parameters.StandAngle = 9.0;

            errors = parameters.Validate();

            Assert.That(errors, Does.Contain("L1"));
            Assert.That(errors, Does.Contain("H1"));
            Assert.That(errors, Does.Contain("Толщина рамки"));
            Assert.That(errors, Does.Contain("Угол наклона"));
        }

        /// <summary>
        /// Проверяет обнаружение некорректных значений NaN.
        /// </summary>
        [Test]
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

            Assert.That(errors, Does.Contain("L1"));
            Assert.That(errors, Does.Contain("H1"));
            Assert.That(errors, Does.Contain("W"));
            Assert.That(errors, Does.Contain("Толщина рамки"));
            Assert.That(errors, Does.Contain("Угол наклона"));
        }

        /// <summary>
        /// Проверяет обнаружение бесконечных числовых значений.
        /// </summary>
        [Test]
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

            Assert.That(errors, Does.Contain("L1"));
            Assert.That(errors, Does.Contain("H1"));
            Assert.That(errors, Does.Contain("W"));
            Assert.That(errors, Does.Contain("Толщина рамки"));
            Assert.That(errors, Does.Contain("Угол наклона"));
        }

        /// <summary>
        /// Проверяет ошибку при превышении максимально допустимой ширины окантовки.
        /// </summary>
        [Test]
        public void Validate_RejectsBorderWidthAboveMaximum()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 150.0,
                FrameHeight = 200.0,
                BorderWidth = 31.0
            };

            string errors = parameters.Validate();

            Assert.That(
                errors,
                Does.Contain("максимально допустимое значение"));
        }

        /// <summary>
        /// Проверяет принятие ширины окантовки, равной максимально допустимой.
        /// </summary>
        [Test]
        public void Validate_AcceptsBorderWidthEqualMaximum()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 150.0,
                FrameHeight = 200.0,
                BorderWidth = 30.0
            };

            Assert.That(parameters.Validate(), Is.Empty);
        }

        /// <summary>
        /// Проверяет пропуск проверки верхней границы окантовки,
        /// если габариты рамки некорректны.
        /// </summary>
        [Test]
        public void Validate_SkipsBorderMaximumCheck_WhenFrameDimensionsAreInvalid()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 119.0,
                FrameHeight = 200.0,
                BorderWidth = 50.0
            };

            string errors = parameters.Validate();

            Assert.That(errors, Does.Contain("L1"));
            Assert.That(
                errors,
                Does.Not.Contain("максимально допустимое значение"));

            parameters.FrameWidth = 150.0;
            parameters.FrameHeight = 119.0;
            parameters.BorderWidth = 50.0;

            errors = parameters.Validate();

            Assert.That(errors, Does.Contain("H1"));
            Assert.That(
                errors,
                Does.Not.Contain("максимально допустимое значение"));
        }

        // Тесты метода ValidateDetailed().

        /// <summary>
        /// Проверяет, что при корректных параметрах
        /// структурированный результат не содержит ошибок.
        /// </summary>
        [Test]
        public void ValidateDetailed_ReturnsEmptyDictionary_WhenParametersAreValid()
        {
            Parameters parameters = new Parameters();

            var errors = parameters.ValidateDetailed();

            Assert.That(errors, Is.Empty);
        }

        /// <summary>
        /// Проверяет определение правильного параметра
        /// при обнаружении ошибки ширины рамки.
        /// </summary>
        [Test]
        public void ValidateDetailed_ReturnsCorrectFieldForInvalidFrameWidth()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 100.0
            };

            var errors = parameters.ValidateDetailed();

            Assert.That(errors.Count, Is.EqualTo(1));

            Assert.That(
                errors.ContainsKey(Parameters.ParameterField.FrameWidth),
                Is.True);
        }

        /// <summary>
        /// Проверяет правильное определение всех параметров,
        /// значения которых не прошли проверку.
        /// </summary>
        [Test]
        public void ValidateDetailed_IdentifiesAllInvalidParameters()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 119.0,
                FrameHeight = 801.0,
                BorderWidth = 14.0,
                FrameThickness = 9.0,
                StandAngle = 41.0
            };

            var errors = parameters.ValidateDetailed();

            Assert.That(errors.Count, Is.EqualTo(5));

            Assert.That(
                errors.ContainsKey(Parameters.ParameterField.FrameWidth),
                Is.True);

            Assert.That(
                errors.ContainsKey(Parameters.ParameterField.FrameHeight),
                Is.True);

            Assert.That(
                errors.ContainsKey(Parameters.ParameterField.BorderWidth),
                Is.True);

            Assert.That(
                errors.ContainsKey(Parameters.ParameterField.FrameThickness),
                Is.True);

            Assert.That(
                errors.ContainsKey(Parameters.ParameterField.StandAngle),
                Is.True);
        }

        /// <summary>
        /// Проверяет наличие сообщения об ошибке
        /// для соответствующего идентификатора параметра.
        /// </summary>
        [Test]
        public void ValidateDetailed_ReturnsMessageForInvalidParameter()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 100.0
            };

            var errors = parameters.ValidateDetailed();

            Assert.That(
                errors[Parameters.ParameterField.FrameWidth],
                Does.Contain("Ширина рамки"));
        }

        /// <summary>
        /// Проверяет, что ошибка ширины окантовки
        /// правильно определяется по идентификатору параметра.
        /// </summary>
        [Test]
        public void ValidateDetailed_IdentifiesBorderWidthError()
        {
            Parameters parameters = new Parameters
            {
                BorderWidth = 10.0
            };

            var errors = parameters.ValidateDetailed();

            Assert.That(
                errors.ContainsKey(Parameters.ParameterField.BorderWidth),
                Is.True);
        }

        /// <summary>
        /// Проверяет, что при некорректных габаритах рамки
        /// не формируется ошибка превышения максимальной ширины окантовки.
        /// </summary>
        [Test]
        public void ValidateDetailed_SkipsBorderMaximumCheck_WhenFrameDimensionsAreInvalid()
        {
            Parameters parameters = new Parameters
            {
                FrameWidth = 100.0,
                FrameHeight = 200.0,
                BorderWidth = 50.0
            };

            var errors = parameters.ValidateDetailed();

            Assert.That(
                errors.ContainsKey(Parameters.ParameterField.FrameWidth),
                Is.True);

            Assert.That(
                errors.ContainsKey(Parameters.ParameterField.BorderWidth),
                Is.False);
        }
    }
}
