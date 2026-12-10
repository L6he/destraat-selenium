using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

//Obiously based off frontendTests1
namespace Destraat_Testing
{
    //teha omaduse testcaseordereri jaoks
    [TestCaseOrderer("Destraat_Testing.PriorityOrderer", "Destraat-Testing")] //ja panna sellele kaks argumenti
    [assembly: CollectionBehaviour(DisableTestParallelization = true)]
    public class CategoriesTests {
        public static string ThisRunGuid { get; set; } 
        public static string[] DataOfCategory1 { get; set; } = { Guid.NewGuid().ToString(), "SeleniumDescription" };
        public static string[] DataOfCategory2 { get; set; } = { Guid.NewGuid().ToString(), "NewDescription" };

        [Fact] //siin on test
        [Order(1)] //järjekorranumber
        public void Should_NavigateToCreate_AddCategory_WithCorrectData()
        {
            //ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(5000);

            IWebElement navigateToCategories = driver.FindElement(By.Id("RL_Categories"));
            navigateToCategories.Click();
            Thread.Sleep(2000);
            IWebElement navigateToCreateCategory = driver.FindElement(By.Id("createCategory"));
            navigateToCreateCategory.Click();

            //tegevus
            InputCategoryData(driver, DataOfCategory1);
            ThisRunGuid = DataOfCategory1[0];

            IWebElement saveButton = driver.FindElement(By.Id("saveCategory"));
            saveButton.Click();

            Thread.Sleep(1500);

            //kontroll
            IWebElement thisCategoryButton = driver.FindElement(By.XPath($"//button[text()='{DataOfCategory1[0]}']"));
            thisCategoryButton.Click();

            string categoryNameDetail = driver.FindElement(By.Id("categoryNameDetail")).Text;
            string categoryDescriptionDetail = driver.FindElement(By.Id("categoryDescriptionDetail")).Text;
           
            driver.Quit();

            Assert.Equal(DataOfCategory1[0], categoryNameDetail);
            Assert.Equal(DataOfCategory1[1], categoryDescriptionDetail);
        }

        [Fact]
        [Order(2)]
        public void Should_NavigateToDetailsOfCategory_WithPreviouslyCorrectData()
        {
            //ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToCategories = driver.FindElement(By.Id("RL_Categories")); //RL for RouterLink... Ohhh thats why we changed it
            navigateToCategories.Click();
            Thread.Sleep(600);
            //tegevus
            IWebElement thisCategory = driver.FindElement(By.XPath($"//button[text()='{idToFind}']"));
            thisCategory.Click();
            Thread.Sleep(1000);

            //kontroll
            string categoryNameDetail = driver.FindElement(By.Id("categoryNameDetail")).Text;
            string categoryDescriptionDetail = driver.FindElement(By.Id("categoryDescriptionDetail")).Text;
            driver.Quit();

            Assert.Equal(DataOfCategory1[0], categoryNameDetail);
            Assert.Equal(DataOfCategory1[1], categoryDescriptionDetail);


        }

        [Fact]
        [Order(3)]
        public void Should_UpdatePreviouslyCreatedCategory_WithNewCorrectData()
        {
            //ülesseade
            FirefoxOptions privateOptions = new FirefoxOptions();
            privateOptions.AddArgument("--private");
            privateOptions.SetPreference("browser.privatebrowsing.autostart", true);

            IWebDriver driver = new FirefoxDriver(privateOptions);

            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToCategories = driver.FindElement(By.Id("RL_Categories")); //RL for RouterLink
            navigateToCategories.Click();
            Thread.Sleep(400);
            //tegevus
            IWebElement thisCategory = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisCategory.Click();
            IWebElement thisEdit = driver.FindElement(By.Id("EditCategory"));
            thisEdit.Click();
            ClearCategoryData(driver);
            Thread.Sleep(1000);
            InputCategoryData(driver, DataOfCategory2);
            IWebElement thisSave = driver.FindElement(By.Id("saveCategory"));
            thisSave.Click();
            ThisRunGuid = DataOfCategory2[0];

            //kontroll
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            string categoryNameDetail = wait.Until(d =>
                d.FindElement(By.Id("categoryName"))).Text;

            string categoryDescriptionDetail =
                driver.FindElement(By.Id("categoryDescription")).Text;
        }

        [Fact]
        [Order(4)]
        public void Should_DeletePreviouslyCreatedCategory_WhenCategoryFound()
        {
            bool canAssert = false;
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToCategories = driver.FindElement(By.Id("RL_Categories"));
            navigateToCategories.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisCategory = driver.FindElement(By.XPath($"//button[text()='{idToFind}']"));
            thisCategory.Click();
            Thread.Sleep(1000);
            //kontroll
            string categoryNameDetail = driver.FindElement(By.Id("categoryNameDetail")).Text;
            string categoryDescriptionDetail = driver.FindElement(By.Id("categoryDescriptionDetail")).Text;

            bool isFound = false;
            if (categoryNameDetail == idToFind && categoryDescriptionDetail == DataOfCategory2[1])
            {
                canAssert = true;

                IWebElement DeleteThis = driver.FindElement(By.Id("DeleteCategory"));
                DeleteThis.Click();
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(1));
                IAlert alert = wait.Until(d => d.SwitchTo().Alert());
                Thread.Sleep(2000);
                alert.Accept();
                Thread.Sleep(1000);
                var elementes = driver.FindElements(By.TagName("button"));
                foreach (IWebElement driverItem in elementes)
                {
                    if (driverItem.Text == idToFind)
                    {
                        isFound = true;
                        break;
                    }
                }
            }

            //ässört
            Assert.True(canAssert);
            Assert.False(isFound);
            driver.Quit();
        }

        private void ClearCategoryData(IWebDriver driver)
        {
            IWebElement inputName = driver.FindElement(By.Id("categoryName"));
            inputName.Clear();

            IWebElement inputDescription = driver.FindElement(By.Id("categoryDescription"));
            inputDescription.Clear();

            inputDescription.SendKeys(Keys.Control + "a");
            inputDescription.SendKeys(Keys.Backspace);
            Thread.Sleep(500);
        }

        private static void InputCategoryData(IWebDriver driver, string[] dataOfCategory)
        {
            IWebElement inputName = driver.FindElement(By.Id("categoryName"));
            inputName.Clear();
            inputName.SendKeys(dataOfCategory[0]);

            IWebElement inputDescription = driver.FindElement(By.Id("categoryDescription"));
            inputDescription.Clear();
            inputDescription.SendKeys(dataOfCategory[1]);
        }
    }
}
