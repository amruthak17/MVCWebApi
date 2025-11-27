using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace MVCWebApi.API
{
    public class APIController : ApiController
    {
        WebApiASPMVCEntities db = new WebApiASPMVCEntities();
        // GET: api/API
        [HttpGet]
        [Route("api/API/getwebapitabs")]
        public IHttpActionResult  Get()
        {
            return Ok(db.WebApiTabs.ToList());
        }

        // GET: api/API/5
        [HttpGet]
        [Route("api/API/getwebapitab/{id}")] //get with id=>to display the details by passing id
        public IHttpActionResult Get(int id)
        {
            WebApiTab employee = db.WebApiTabs.Find(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee); //return data corresponding to the id=>return single record
          
        }

        // POST: api/API
        [HttpPost]
        [Route("api/API/postwebapitab")]
        public IHttpActionResult Post([FromBody]WebApiTab webApiTab)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            db.WebApiTabs.Add(webApiTab);
            db.SaveChanges();
            return Ok(200);
        }

        // PUT: api/API/5
        [HttpPut]
        [Route("api/API/webapiputtab/{id}")]
        public IHttpActionResult Put(int id, [FromBody]WebApiTab webApiTab)
        {
            db.Entry(webApiTab).State = EntityState.Modified;
            db.SaveChanges();
            return Ok(200);
        }

        // DELETE: api/API/5
        [HttpDelete]
        [Route("api/API/deletewebapitab/{id}")]
        public IHttpActionResult Delete(int id)
        {
            WebApiTab webApiTab = db.WebApiTabs.Find(id);
            if(webApiTab==null)
            {
                return NotFound();
            }
            
            db.WebApiTabs.Remove(webApiTab);
            db.SaveChanges();
            return Ok(webApiTab);
        }
        
    }
}
