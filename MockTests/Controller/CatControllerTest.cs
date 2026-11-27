using Microsoft.AspNetCore.Mvc;
using mock.depart.Controllers;
using mock.depart.Models;
using mock.depart.Services;
using mock.Exceptions;
using Moq;
using NuGet.ContentModel;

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

            serviceMock.Setup(c => c.Get(It.IsAny<int>())).Returns(value : null);
            controller.Setup(x => x.UserId).Returns("1111");

            var actionResult = controller.Object.DeleteCat(1).Result;
            var result = actionResult as NotFoundResult;

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void TestDeleteCatNotYours()
        {
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            // Notez l'utilisation de CallBase = true
            // On veut un véritable objet CatsController et changer son comportement seulement pour la propriété UserId!
            // L'option CallBase = true nous permet de garder le comportement normal des méthode de la classe. 
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };

            CatOwner co = new CatOwner
            {
                Id = "1112"
            };

            Cat cat = new Cat
            {
                Id = 1,
                Name = "Timothee",
                CuteLevel = Cuteness.BarelyOk,
                CatOwner = co
            };

            serviceMock.Setup(c => c.Get(It.IsAny<int>())).Returns(cat);
            controller.Setup(x => x.UserId).Returns("1111");

            var actionResult = controller.Object.DeleteCat(1).Result;
            var result = actionResult as BadRequestObjectResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Cat is not yours", result.Value);
        }

        [TestMethod]
        public void TestDeleteCatTooCute()
        {
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            // Notez l'utilisation de CallBase = true
            // On veut un véritable objet CatsController et changer son comportement seulement pour la propriété UserId!
            // L'option CallBase = true nous permet de garder le comportement normal des méthode de la classe. 
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };

            CatOwner co = new CatOwner
            {
                Id = "1111"
            };

            Cat cat = new Cat
            {
                Id = 1,
                Name = "Timothee",
                CuteLevel = Cuteness.YouCanKeepIt,
                CatOwner = co
            };

            serviceMock.Setup(c => c.Get(It.IsAny<int>())).Returns(cat);
            controller.Setup(x => x.UserId).Returns("1111");

            var actionResult = controller.Object.DeleteCat(1).Result;
            var result = actionResult as BadRequestObjectResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Cat is too cute", result.Value);
        }

        [TestMethod]
        public void TestDeleteCatCode18()
        {
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            // Notez l'utilisation de CallBase = true
            // On veut un véritable objet CatsController et changer son comportement seulement pour la propriété UserId!
            // L'option CallBase = true nous permet de garder le comportement normal des méthode de la classe. 
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };

            CatOwner co = new CatOwner
            {
                Id = "1111"
            };

            Cat cat = new Cat
            {
                Id = 1,
                Name = "Timothee",
                CuteLevel = Cuteness.YouCanKeepIt,
                CatOwner = co
            };

            serviceMock.Setup(c => c.Get(It.IsAny<int>())).Throws(new Code18Exception());
            controller.Setup(c => c.UserId).Returns(value: "1111");
            var actionResult = controller.Object.DeleteCat(1).Result;
            var result = actionResult as UnauthorizedResult;

            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void TestChiffreChanceuxOk()
        {
            Mock<CatsService> serviceMock = new Mock<CatsService>();
            // Notez l'utilisation de CallBase = true
            // On veut un véritable objet CatsController et changer son comportement seulement pour la propriété UserId!
            // L'option CallBase = true nous permet de garder le comportement normal des méthode de la classe. 
            Mock<CatsController> controller = new Mock<CatsController>(serviceMock.Object) { CallBase = true };

            serviceMock.SetupSequence(x => x.ChiffreChanceux()).Returns(33).Returns(42).Returns(67);

            var actionResult1 = controller.Object.ChiffreChanceux();
            var result1 = actionResult1.Result as OkObjectResult;
            Assert.IsNotNull(result1);
            Assert.AreEqual(33, result1!.Value);

            var actionResult2 = controller.Object.ChiffreChanceux();
            var result2 = actionResult2.Result as OkObjectResult;
            Assert.IsNotNull(result2);
            Assert.AreEqual(42, result2!.Value);

            var actionResult3 = controller.Object.ChiffreChanceux();
            var result3 = actionResult3.Result as OkObjectResult;
            Assert.IsNotNull(result3);
            Assert.AreEqual(67, result3!.Value);
        }
    }
}
