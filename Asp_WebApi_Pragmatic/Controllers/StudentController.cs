using Asp_WbeApi_Pragmatic.Servers;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Asp_WbeApi_Pragmatic.Controllers
{

    [ApiController]
    public class StudentController:ControllerBase
    {

        private List<clsStudent> _StudentList => new List<clsStudent>()
        {
            new clsStudent(){ Id = 1,Fullname = "Sabri Zekkour ferhat"},
            new clsStudent(){ Id = 2,Fullname = "Mohammed Ali"},
            new clsStudent(){ Id = 3,Fullname = "Fatima Gharbi"}
        };


        [HttpGet("Students")]
        public IEnumerable<clsStudent> index()
        {
            return _StudentList;
        }



        [HttpGet("Students/id={id}")]
        public ActionResult<clsStudent> view(int id)
        {
            if (id > 0 && _StudentList.Count > 0)
            {
                var student = _StudentList[id - 1];

                return Ok(student);
            }

            return NotFound();
        }

     


    }
}
