using Microsoft.AspNetCore.Mvc;
using mock.depart.Controllers;
using mock.depart.Models;
using mock.depart.Services;
using Moq;

namespace MockTests.Controller
{
    [TestClass]
    public sealed class CatControllerTest
    {
        public CatControllerTest()
        {

        }

        [TestInitialize]
        public void Init()
        {

        }

        [TestCleanup]
        public void Dispose()
        {

        }

        [TestMethod]
        public void TestDeleteCatOk()
        {
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            // Notez l'utilisation de CallBase = true
            // On veut un véritable objet CatsController et changer son comportement seulement pour la propriété UserId!
            // L'option CallBase = true nous permet de garder le comportement normal des méthode de la classe. 
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };

            CatOwner co = new CatOwner { 
                Id = "1111"
            };
            Cat cat = new Cat
            {
                Id = 1,
                Name = "Timothee",
                CuteLevel = Cuteness.BarelyOk,
                CatOwner = co
            };

            serviceMock.Setup(c => c.Get(It.IsAny<int>())).Returns(cat);
            serviceMock.Setup(c => c.Delete(It.IsAny<int>())).Returns(cat);
            controller.Setup(x => x.UserId).Returns("1111");

            var actionResult = controller.Object.DeleteCat(1).Result;
            var result = actionResult as OkObjectResult;

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void TestDeleteCatNotFound()
        {
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            // Notez l'utilisation de CallBase = true
            // On veut un véritable objet CatsController et changer son comportement seulement pour la propriété UserId!
            // L'option CallBase = true nous permet de garder le comportement normal des méthode de la classe. 
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };
        }

        [TestMethod]
        public void TestDeleteCatNotYours()
        {
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            // Notez l'utilisation de CallBase = true
            // On veut un véritable objet CatsController et changer son comportement seulement pour la propriété UserId!
            // L'option CallBase = true nous permet de garder le comportement normal des méthode de la classe. 
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };
        }

        [TestMethod]
        public void TestDeleteCatTooCute()
        {
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            // Notez l'utilisation de CallBase = true
            // On veut un véritable objet CatsController et changer son comportement seulement pour la propriété UserId!
            // L'option CallBase = true nous permet de garder le comportement normal des méthode de la classe. 
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };
        }

        [TestMethod]
        public void TestDeleteCatCode18()
        {
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            // Notez l'utilisation de CallBase = true
            // On veut un véritable objet CatsController et changer son comportement seulement pour la propriété UserId!
            // L'option CallBase = true nous permet de garder le comportement normal des méthode de la classe. 
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };
        }
    }
}
