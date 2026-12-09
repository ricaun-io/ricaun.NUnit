using NUnit.Framework;
using System;

namespace ricaun.NUnit.Tests
{
    public class FilterTests
    {
        private string Name => Guid.NewGuid().ToString();

        [SetUp]
        public void SetUp_Reset()
        {
            TestEngineFilter.Reset();
        }

        [TearDown]
        public void TearDown_Reset()
        {
            TestEngineFilter.Reset();
        }

        [Test]
        public void TestEngineFilter_GetNames_Empty()
        {
            var names = TestEngineFilter.GetNames();
            Assert.IsEmpty(names);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void TestEngineFilter_GetNames_Add_Contains(int length)
        {
            for (int i = 0; i < length; i++)
            {
                var name = Name;
                TestEngineFilter.Add(name);
                var names = TestEngineFilter.GetNames();
                Assert.Contains(name, names);
            }
            Assert.AreEqual(length, TestEngineFilter.GetNames().Length);
        }

        [Test]
        public void TestEngineFilter_ExplicitEnabled_IsFalse()
        {
            Assert.IsFalse(TestEngineFilter.ExplicitEnabled);
        }

        [Test]
        public void TestEngineFilter_ExplicitEnabled_Add_IsTrue()
        {
            TestEngineFilter.Add(Name);
            Assert.IsTrue(TestEngineFilter.ExplicitEnabled);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void TestEngineFilter_HasName_Add_IsTrue(int length)
        {
            for (int i = 0; i < length; i++)
            {
                var name = Name;
                TestEngineFilter.Add(name);
                Assert.IsTrue(TestEngineFilter.HasName(name));
            }
            Assert.AreEqual(length, TestEngineFilter.GetNames().Length);
        }

        [Test]
        public void TestEngineFilter_HasName_NullOrEmpty_IsFalse()
        {
            Assert.IsFalse(TestEngineFilter.HasName(null));
            Assert.IsFalse(TestEngineFilter.HasName(string.Empty));
        }

        [Test]
        public void TestEngineFilter_Add_NullOrEmpty_IsEmpty()
        {
            TestEngineFilter.Add(null);
            Assert.IsEmpty(TestEngineFilter.GetNames());
            TestEngineFilter.Add(string.Empty);
            Assert.IsEmpty(TestEngineFilter.GetNames());
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void TestEngineFilter_Add_Star_HasName_IsTrue(int length)
        {
            TestEngineFilter.Add("*");
            for (int i = 0; i < length; i++)
            {
                Assert.IsTrue(TestEngineFilter.HasName(Name));
            }
        }
    }
}