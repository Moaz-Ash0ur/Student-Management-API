using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Student_BLL;
using Student_BLL.DTOs;

namespace StudentApi.Controllers
{

    [Authorize]
    [Route("api/[controller]")]
    [ApiController] 
    public class StudentsController : ControllerBase
    {

        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }


      
        [HttpGet("All",Name = "GetAllStudents")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<IEnumerable<StudentDTO>> GetStudents()
        {
            return Ok(_studentService.GetAll());
        }


        [HttpGet("Passed",Name = "GetPassedStudents")]
        public ActionResult<IEnumerable<StudentDTO>> GetPassedStudents()
        {
            return Ok(_studentService.GetPassedStudents());
        }


       // [Authorize(Roles = "Admin")]
       // [ProducesResponseType(StatusCodes.Status401Unauthorized)]
       // [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpGet("AverageGrade", Name = "GetAverageGrade")]
        public ActionResult<double> GetAverageGrade()
        {
            if(_studentService.GetAll().Count() == 0)
            {
                return NotFound();
            }
            
            var avg = _studentService.GetAllAverage();
            return Ok(avg);
        }
  


        [HttpGet("{id}", Name = "GetStudentById")]
        //make the status code be erady for your return condetion and show in documation
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<StudentDTO> GetById(int id)
        {

            if (id < 0) return BadRequest("Invalid ID !!");
            
            var student = _studentService.GetById(id);

            return student == null ? NotFound($"Student wiht id {id} was not found !") : student;

        }



        [HttpPost("Add", Name = "AddNewStudent")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<StudentDTO> AddStudent(StudentDTO newStudent) {
        
         if(newStudent == null || string.IsNullOrEmpty(newStudent.Name) ||
          newStudent.Age < 0 || newStudent.Grade < 0 || newStudent.Grade > 100)
            {
                return BadRequest("Invalid Student Data !");
            }

            var createdStudent = _studentService.Add(newStudent);        
            
           return CreatedAtRoute("GetStudentById", new {id = createdStudent.Id}, createdStudent);

        }


        [HttpPut("{id}", Name = "UpdateStudent")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult UpdateStudent(int id, StudentDTO updatedStudent)
        {
            if (id < 1 || updatedStudent == null || string.IsNullOrEmpty(updatedStudent.Name) || updatedStudent.Age < 0 || updatedStudent.Grade < 0)
            {
                return BadRequest("Invalid student data.");
            }

            var student = _studentService.GetAll().FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            updatedStudent.Id = id;
            _studentService.Update(updatedStudent);

            return Ok(updatedStudent);

        }


        [HttpDelete("{id}", Name = "DeleteStudent")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult DeleteStudent(int id)
        {
            if( id < 0 ) return BadRequest("Invalid Id!");
            
            var student = _studentService.GetAll().FirstOrDefault(s => s.Id == id);

            if(student == null)  
            return  NotFound($"Student wiht id {id} was not found !");

            _studentService.Delete(id);
            return Ok($"Student wiht id {id} deletd successfully");

        }

           
        [HttpPost("UploadImage")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No File Uploaded!");

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

        //    var imageUrl = $"{Request.Scheme}://{Request.Host}/Uploads/{fileName}";

            return Ok(new { Message = "Image Upload Successfully" , filePath });
        }


        [HttpGet("GetImage/{fileName}")]
        public IActionResult GetImage(string fileName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound("Image not found.");

            var image = System.IO.File.OpenRead(filePath);
            var mimeType = GetMimeType(filePath);

            return File(image, mimeType);
        }

        private string GetMimeType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                _ => "application/octet-stream",
            };
        }



        /*
         
         private string GetMimeType(string filePath)
{
    var extension = Path.GetExtension(filePath).ToLowerInvariant();

    return extension switch
    {
        // Images
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".gif" => "image/gif",
        ".bmp" => "image/bmp",
        ".webp" => "image/webp",

        // Documents
        ".pdf" => "application/pdf",
        ".doc" => "application/msword",
        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        ".xls" => "application/vnd.ms-excel",
        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        ".ppt" => "application/vnd.ms-powerpoint",
        ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        ".txt" => "text/plain",

        // Audio
        ".mp3" => "audio/mpeg",
        ".wav" => "audio/wav",

        // Video
        ".mp4" => "video/mp4",
        ".avi" => "video/x-msvideo",
        ".mov" => "video/quicktime",
        ".mkv" => "video/x-matroska",

        // Compressed
        ".zip" => "application/zip",
        ".rar" => "application/vnd.rar",
        ".7z" => "application/x-7z-compressed",

        // Default fallback
        _ => "application/octet-stream",
    };
}

         
         

        [HttpPost("UploadWord")]
        public async Task<IActionResult> UploadWord(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("لم يتم اختيار أي ملف.");

            // السماح فقط بملفات Word
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension != ".doc" && extension != ".docx")
                return BadRequest("مسموح فقط برفع ملفات Word (.doc, .docx).");

            // تحديد مجلد التخزين
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "WordFiles");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // اسم جديد للملف
            var fileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(folderPath, fileName);

            // تخزين الملف
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // رابط تحميل الملف
            var fileUrl = $"{Request.Scheme}://{Request.Host}/WordFiles/{fileName}";

            return Ok(new { Message = "تم رفع الملف بنجاح", FileUrl = fileUrl });
        }

        [HttpGet("GetWord/{fileName}")]
        public IActionResult GetWord(string fileName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "WordFiles", fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound("الملف غير موجود");

            var mimeType = fileName.EndsWith(".docx")
                ? "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
                : "application/msword";

            var fileStream = System.IO.File.OpenRead(filePath);
            return File(fileStream, mimeType, fileName); // تنزيل الملف مع اسمه
        }
        */

    }
}
