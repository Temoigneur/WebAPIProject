using System.Collections.Generic;
using WebAPIProject.Models.Guidelines;

namespace WebAPIProject.Models.Guidelines
{
    public class GuidelineRoot
    {
        public Dictionary<string, ClassificationGuidelines>? Classifications { get; set; }
    }
}


