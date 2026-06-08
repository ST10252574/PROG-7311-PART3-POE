using Microsoft.AspNetCore.Http;
using Moq;
using SabeinGLMS.API.Services;
using Xunit;

namespace SabeinGLMS.Tests.Unit
{
    public class FileServiceTests
    {
        private static FileService CreateService()
        {
            var env = new Mock<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>();
            env.Setup(e => e.WebRootPath).Returns(Path.GetTempPath());
            return new FileService(env.Object);
        }

        private static IFormFile CreateMockFile(string fileName, string contentType = "application/pdf")
        {
            var content = "Test file content";
            var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
            var file = new Mock<IFormFile>();
            file.Setup(f => f.FileName).Returns(fileName);
            file.Setup(f => f.Length).Returns(stream.Length);
            file.Setup(f => f.ContentType).Returns(contentType);
            file.Setup(f => f.OpenReadStream()).Returns(stream);
            file.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                .Returns<Stream, CancellationToken>((s, ct) => stream.CopyToAsync(s, ct));
            return file.Object;
        }

        [Fact]
        public void ValidatePdf_ValidPdf_DoesNotThrow()
        {
            var service = CreateService();
            var file = CreateMockFile("agreement.pdf");
            var ex = Record.Exception(() => service.ValidatePdf(file));
            Assert.Null(ex);
        }

        [Fact]
        public void ValidatePdf_ExeFile_ThrowsInvalidOperationException()
        {
            var service = CreateService();
            var file = CreateMockFile("malware.exe", "application/octet-stream");
            Assert.Throws<InvalidOperationException>(() => service.ValidatePdf(file));
        }

        [Fact]
        public void ValidatePdf_DocxFile_ThrowsInvalidOperationException()
        {
            var service = CreateService();
            var file = CreateMockFile("document.docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document");
            Assert.Throws<InvalidOperationException>(() => service.ValidatePdf(file));
        }

        [Fact]
        public void ValidatePdf_JpgFile_ThrowsInvalidOperationException()
        {
            var service = CreateService();
            var file = CreateMockFile("photo.jpg", "image/jpeg");
            Assert.Throws<InvalidOperationException>(() => service.ValidatePdf(file));
        }

        [Fact]
        public void ValidatePdf_NullFile_ThrowsArgumentException()
        {
            var service = CreateService();
            Assert.Throws<ArgumentException>(() => service.ValidatePdf(null!));
        }

        [Fact]
        public void ValidatePdf_EmptyFile_ThrowsArgumentException()
        {
            var service = CreateService();
            var file = new Mock<IFormFile>();
            file.Setup(f => f.Length).Returns(0);
            file.Setup(f => f.FileName).Returns("empty.pdf");
            Assert.Throws<ArgumentException>(() => service.ValidatePdf(file.Object));
        }

        [Fact]
        public void ValidatePdf_UppercasePdfExtension_DoesNotThrow()
        {
            var service = CreateService();
            var file = CreateMockFile("AGREEMENT.PDF");
            var ex = Record.Exception(() => service.ValidatePdf(file));
            Assert.Null(ex);
        }

        [Fact]
        public void ValidatePdf_PdfWithSpacesInName_DoesNotThrow()
        {
            var service = CreateService();
            var file = CreateMockFile("signed agreement contract.pdf");
            var ex = Record.Exception(() => service.ValidatePdf(file));
            Assert.Null(ex);
        }
    }
}
