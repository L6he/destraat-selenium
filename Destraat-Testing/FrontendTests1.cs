using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace Destraat_Testing
{
    //teha omaduse testcaseordereri jaoks
    [TestCaseOrderer("Destraat_Testing.PriorityOrderer", "Destraat-Testing")] //ja panna sellele kaks argumenti
    [assembly: CollectionBehaviour(DisableTestParallelization = true)]
    public class FrontendTests1
    {
        public static string ThisRunGuid { get; set; }
        public string[] DataOfWad1 { get; set; } = { "", "SeleniumDescription", "26112026", Guid.NewGuid().ToString(), "https://google.com" };
        public string[] DataOfWad2 { get; set; } = { "", "NewDescription", "22222222", Guid.NewGuid().ToString(), "https://neti.ee" };

        [Fact] //siin on test
        [Order(1)] //järjekorranumber
        public void Should_NavigateToCreate_AddWad_WithCorrectData()
        {
            //ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(200);

            IWebElement navigateToWads = driver.FindElement(By.Id("RL_Wads"));
            navigateToWads.Click();
            Thread.Sleep(200);
            IWebElement navigateToCreateWad = driver.FindElement(By.Id("CreateWad"));
            navigateToCreateWad.Click();
            //tegevus
            InputWadData(driver, DataOfWad1);
            ThisRunGuid = DataOfWad1[3];

            IWebElement saveButton = driver.FindElement(By.Id("saveWad"));
            saveButton.Click();

            Thread.Sleep(250);

            //kontroll
            IWebElement thisWadButton = driver.FindElement(By.XPath($"//button[text()='{DataOfWad1[3]}']"));
            thisWadButton.Click();

            string wadNameDetail = driver.FindElement(By.Id("wadNameDetail")).Text;
            string wadDescriptionDetail = driver.FindElement(By.Id("wadDescriptionDetail")).Text;
            string wadCategoryDetail = driver.FindElement(By.Id("wadCategoryDetail")).Text;

            driver.Quit();

            //Assert.Equal(DataOfWad1[0], wadNameDetail);
            Assert.Equal(DataOfWad1[1], wadDescriptionDetail);
            Assert.Equal(DataOfWad1[3], wadCategoryDetail);
        }
        [Fact]
        [Order(2)]
        public void Should_NavigateToDetailsOfWad_WithPreviouslyCorrectData()
        {
            //ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToWads = driver.FindElement(By.Id("RL_Wads")); //RL for RouterLink
            navigateToWads.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisWad = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisWad.Click();
            Thread.Sleep(1000);

            //kontroll
            string wadNameDetail = driver.FindElement(By.Id("wadNameDetail")).Text;
            string wadDescriptionDetail = driver.FindElement(By.Id("wadDescriptionDetail")).Text;
            string wadCategoryDetail = driver.FindElement(By.Id("wadCategoryDetail")).Text;

            driver.Quit();

            Assert.Equal(ThisRunGuid, wadNameDetail);
            Assert.Equal(DataOfWad1[1], wadDescriptionDetail);
            Assert.Equal(ThisRunGuid, wadCategoryDetail);
        }

        [Fact]
        [Order(3)]
        public void Should_UpdatePreviouslyCreatedWad_WithNewCorrectData()
        {
            //ülesseade
            FirefoxOptions privateOptions = new FirefoxOptions();
            privateOptions.AddArgument("--private");
            privateOptions.SetPreference("browser.privatebrowsing.autostart", true);

            IWebDriver driver = new FirefoxDriver(privateOptions);

            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToWads = driver.FindElement(By.Id("RL_Wads")); //RL for RouterLink
            navigateToWads.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisWad = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisWad.Click();
            IWebElement thisEdit = driver.FindElement(By.Id("EditWad"));
            thisEdit.Click();
            ClearWadData(driver);
            Thread.Sleep(1000);
            InputWadData(driver, DataOfWad2);
            IWebElement thisSave = driver.FindElement(By.Id("SaveWad"));
            thisSave.Click();
            ThisRunGuid = DataOfWad2[3];

            //kontroll
            string wadNameDetail = driver.FindElement(By.Id("wadNameDetail")).Text;
            string wadDescriptionDetail = driver.FindElement(By.Id("wadDescriptionDetail")).Text;
            string wadCategoryDetail = driver.FindElement(By.Id("wadCategoryDetail")).Text;

            driver.Quit();

            Assert.Equal(ThisRunGuid, wadNameDetail);
            Assert.Equal(DataOfWad2[1], wadDescriptionDetail);
            Assert.Equal(ThisRunGuid, wadCategoryDetail);
        }

        [Fact]
        [Order(4)]
        public void Should_DeletePreviouslyCreatedWad_WhenWadFound()
        {
            bool canAssert = false;
            //Ülesseade
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "http://localhost:5173";
            Thread.Sleep(2000);

            string idToFind = ThisRunGuid;

            IWebElement navigateToWads = driver.FindElement(By.Id("RL_Wads"));
            navigateToWads.Click();
            Thread.Sleep(200);
            //tegevus
            IWebElement thisWad = driver.FindElement(By.XPath($"//button[text()='{ThisRunGuid}']"));
            thisWad.Click();
            Thread.Sleep(1000);
            //kontroll
            string wadNameDetail = driver.FindElement(By.Id("wadNameDetail")).Text;
            string wadDescriptionDetail = driver.FindElement(By.Id("wadDescriptionDetail")).Text;
            string wadCategoryDetail = driver.FindElement(By.Id("wadCategoryDetail")).Text;
            bool isFound = false;
            if (wadNameDetail == ThisRunGuid && wadDescriptionDetail == DataOfWad2[1] && wadCategoryDetail == ThisRunGuid)
            {
                canAssert = true;

                IWebElement DeleteThis = driver.FindElement(By.Id("DeleteWad"));
                DeleteThis.Click();
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(1));
                IAlert alert = wait.Until(d => d.SwitchTo().Alert());
                Thread.Sleep(2000);
                alert.Accept();
                Thread.Sleep(1000);
                var elementes = driver.FindElements(By.TagName("button"));
                foreach (IWebElement driverItem in elementes)
                {
                    if (driverItem.Text == ThisRunGuid)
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

        private void ClearWadData(IWebDriver driver)
        {
            IWebElement inputName = driver.FindElement(By.Id("wadName"));
            inputName.Clear();

            IWebElement inputDescription = driver.FindElement(By.Id("wadDescription"));
            inputDescription.Clear();

            IWebElement releaseDate = driver.FindElement(By.Id("releaseDate"));
            releaseDate.Click();
            releaseDate.Clear();

            IWebElement categoryId = driver.FindElement(By.Id("categoryId"));
            categoryId.Clear();

            IWebElement imageUrl = driver.FindElement(By.Id("imageUrl"));
            imageUrl.Clear();
            Thread.Sleep(500);

            inputDescription.SendKeys(Keys.Control + "a");
            inputDescription.SendKeys(Keys.Backspace);
            Thread.Sleep(500);

            imageUrl.SendKeys(Keys.Control + "a");
            imageUrl.SendKeys(Keys.Backspace);
            Thread.Sleep(500);
        }

        private static void InputWadData(IWebDriver driver, string[] dataOfWad)
        {
            IWebElement inputName = driver.FindElement(By.Id("wadName"));
            inputName.Clear();
            inputName.Click();
            inputName.SendKeys(dataOfWad[3]);

            IWebElement inputDescription = driver.FindElement(By.Id("wadDescription"));
            inputDescription.Clear();
            inputDescription.Click();
            inputDescription.SendKeys(dataOfWad[1]);

            IWebElement releaseDate = driver.FindElement(By.Id("releaseDate")); //inputReleaseDate renamed for consistency, check if it matches with the project
            releaseDate.Clear();
            releaseDate.Click();
            releaseDate.SendKeys(dataOfWad[2]);

            IWebElement categoryId = driver.FindElement(By.Id("categoryId")); //this too
            categoryId.Clear();
            categoryId.Click();
            categoryId.SendKeys(dataOfWad[3]);

            IWebElement imageUrl = driver.FindElement(By.Id("imageUrl")); //oh and this
            imageUrl.Clear();
            imageUrl.Click();
            imageUrl.SendKeys(dataOfWad[4]);
        }

    }
}
