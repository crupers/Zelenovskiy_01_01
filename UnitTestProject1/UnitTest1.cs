using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Zelenovskiy_01_02;
namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        
       
            [TestMethod]
            public void Q_BaseMethod_CalculatesCorrectly()
            {

            var tov = new Fitnes1("колбаса", 12, 34);
                // Act
                double result = tov.Q();

                // Assert
                double expected = 34 * 8 + 12 * 5;
                Assert.AreEqual(expected, result);
            }
        [TestMethod]
        public void Q_Collory1_Fitnes2()
        {
           
            var tov = new Fitnes2("хлеб", 12, 34, 20);
            double Q = 34 * 8 + 12 * 5;
            // Act
            double result = tov.Q();

            // Assert
            double expected = Q * 1.2 + 20 * 9; 
            Assert.AreEqual(expected, result);
        }
        [TestMethod]
        public void Q_Collory2_Fitnes2()
        {
        
            var tov = new Fitnes2("хлеб2", 12, 34, 40);
            double Q = 34 * 8 + 12 * 5;
            // Act
            double result = tov.Q();

            // Assert
            double expected = Q * 1.5 + 40 * 10;
            Assert.AreEqual(expected, result);
        }
    }
    }

