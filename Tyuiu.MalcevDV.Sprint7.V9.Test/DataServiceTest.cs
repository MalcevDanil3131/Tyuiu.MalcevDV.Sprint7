using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using Tyuiu.MalcevDV.Sprint7.V9.Lib;

namespace Tyuiu.MalcevDV.Sprint7.V9.Test
{
    [TestClass]
    public class DataServiceTests_II
    {
        private DataService_II dataService_II = null!;
        private List<VideoClip_II> testData_II = null!;

        [TestInitialize]
        public void Init()
        {
            dataService_II = new DataService_II();

            testData_II = new List<VideoClip_II>
            {
                new VideoClip_II
                {
                    Id = 1,
                    Title = "Believer",
                    Artist = "Imagine Dragons",
                    Genre = "Rock",
                    Year = 2017,
                    DurationSeconds = 204,
                    Rating = 4.8
                },
                new VideoClip_II
                {
                    Id = 2,
                    Title = "Bad Guy",
                    Artist = "Billie Eilish",
                    Genre = "Pop",
                    Year = 2019,
                    DurationSeconds = 194,
                    Rating = 4.5
                },
                new VideoClip_II
                {
                    Id = 3,
                    Title = "Numb",
                    Artist = "Linkin Park",
                    Genre = "Rock",
                    Year = 2003,
                    DurationSeconds = 185,
                    Rating = 4.9
                }
            };
        }

        [TestMethod]
        public void GetCount_ReturnsCorrectValue()
        {
            Assert.AreEqual(3, dataService_II.GetCount(testData_II));
        }

        [TestMethod]
        public void GetAverageRating_ReturnsCorrectValue()
        {
            double result = dataService_II.GetAverageRating(testData_II);
            Assert.AreEqual(4.73, result, 0.01);
        }

        [TestMethod]
        public void FilterByGenre_ReturnsOnlyRock()
        {
            var result = dataService_II.FilterByGenre(testData_II, "Rock");
            Assert.AreEqual(2, result.Count);
        }

        [TestMethod]
        public void SortByRatingDesc_ReturnsHighestFirst()
        {
            var result = dataService_II.SortByRatingDesc(testData_II);
            Assert.AreEqual(4.9, result[0].Rating);
        }
    }
}
