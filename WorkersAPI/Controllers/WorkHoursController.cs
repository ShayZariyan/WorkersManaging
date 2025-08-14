using System;
using System.Collections.Generic;
using System.Web.Http;
using BLL;
using DAL;
using DATA;

namespace WorkersAPI.controllers
{
    public class WorkHoursController : ApiController
    {
        public IEnumerable<WorkHour> Get(int eid, int year, int month)
        {
            return WorkHourDAL.GetByEmployeeMonth(eid, year, month);
        }
        public WorkHour Put([FromBody] WorkHour w)
        {
            WorkHourDAL.Upsert(w);
            return w;
        }
        public int Delete(int eid, string date)
        {
            DateTime d;
            if (!DateTime.TryParse(date, out d)) return -1;

            WorkHour.DeleteDay(eid, d);
            return 0;
        }
    }
}
