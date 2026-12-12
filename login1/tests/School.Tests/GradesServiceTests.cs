using System.Collections.Generic;
using School.Business.Models;
using School.Business.Services;
using Xunit;

namespace School.Tests
{
    public class GradingCalculatorTests
    {
        [Theory]
        [InlineData(18, 5, 20)]      // 18/20
        [InlineData(15, 5, 20)]
        [InlineData(0, 5, 0)]
        public void SubjectAverage20_ScalesCorrectly(decimal weighted, decimal weight, decimal expected)
        {
            Assert.Equal(expected, GradesService.SubjectAverage20(weighted, weight));
        }

        [Fact]
        public void GeneralAverage_RespectsCoefficients()
        {
            var subjects = new List<StudentSubjectResult>
            {
                new StudentSubjectResult { OutOf20 = 16m, Coefficient = 4m },  // رياضيات
                new StudentSubjectResult { OutOf20 = 10m, Coefficient = 2m },  // علوم
                new StudentSubjectResult { OutOf20 = 12m, Coefficient = 1m }   // رياضة
            };
            // (64 + 20 + 12) / 7 = 13.71
            Assert.Equal(13.71m, GradesService.GeneralAverage(subjects));
        }

        [Theory]
        [InlineData(16, "ممتاز")]
        [InlineData(14, "جيد جداً")]
        [InlineData(12, "جيد")]
        [InlineData(10, "مقبول")]
        [InlineData(9.99, "راسب")]
        public void ArabicGrade_MapsThresholds(decimal avg, string expected)
        {
            Assert.Equal(expected, GradesService.ArabicGrade(avg));
        }

        [Theory]
        [InlineData(18, "A+")]
        [InlineData(16, "A")]
        [InlineData(14, "B+")]
        [InlineData(12, "B")]
        [InlineData(10, "C+")]
        [InlineData(8, "C")]
        [InlineData(6, "D")]
        [InlineData(4, "F")]
        public void LetterGrade_MapsThresholds(decimal avg, string expected)
        {
            Assert.Equal(expected, GradesService.LetterGrade(avg));
        }

        [Theory]
        [InlineData(-1, 20, "ERR_VALIDATION")]
        [InlineData(21, 20, "ERR_VALIDATION")]
        [InlineData(20, 20, null)]
        [InlineData(0, 20, null)]
        public void ValidateScore_EnforcesRange(decimal score, decimal max, string expected)
        {
            Assert.Equal(expected, GradesService.ValidateScore(score, max));
        }

        [Fact]
        public void Rank_OrdersDescending()
        {
            var list = new List<StudentReport>
            {
                new StudentReport { StudentName = "ب", GeneralAverage = 12m },
                new StudentReport { StudentName = "أ", GeneralAverage = 17m }
            };
            var ranked = GradesService.Rank(list);
            Assert.Equal("أ", ranked[0].StudentName);
            Assert.Equal(17m, ranked[0].GeneralAverage);
        }
    }
}
