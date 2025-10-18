using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RflCrud.Models
{
    public class UpdateHistory
    {
        public Guid Id { get; set; }
        public string TableName { get; set; }
        public int RecordId { get; set; }
        public string RoleGroup { get; set; }

        public Guid? FirstUserId { get; set; }
        public Guid? LastUserId { get; set; }

        public DateTime FirstUpdateUtc { get; set; }
        public DateTime LastUpdateUtc { get; set; }

        public string FirstChangedFields { get; set; } // JSON
        public string LastChangedFields { get; set; } // JSON
    }

    public class UpdateHistoryEvent
    {
        public long Id { get; set; }
        public Guid HistId { get; set; }
        public DateTime EventUtc { get; set; }
        public Guid? UserId { get; set; }
        public string ChangedFields { get; set; } // JSON
    }

    public class FieldChange
    {
        public string Field { get; set; }
        public string Old { get; set; }
        public string New { get; set; }
    }

}
