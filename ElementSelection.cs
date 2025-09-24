using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using ElementSelection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementSelection
{
    [Transaction(TransactionMode.Manual)]
    public class Main : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var uiapp = commandData.Application;
            var uidoc = uiapp.ActiveUIDocument;
            var app = uiapp.Application;
            var doc = uidoc.Document;

            var collector = new FilteredElementCollector(doc);

            // Collecting elements based on their category and type
            //collector.OfCategory(BuiltInCategory.OST_Walls).WhereElementIsNotElementType();

            // Collecting elements based on their class
            //collector.OfClass(typeof(WallType));   // Put the class name

            // Using multiple category filters
            //var categories = new List<BuiltInCategory> { BuiltInCategory.OST_CurtainWallMullions };
            //var elementCategoryFilter = new ElementMulticategoryFilter(categories);
            //collector.WherePasses(elementCategoryFilter);

            // Using Logical And filter
            ElementClassFilter familyInstanceFilter = new ElementClassFilter(typeof(FamilyInstance));
            ElementCategoryFilter doorCategoryFilter = new ElementCategoryFilter(BuiltInCategory.OST_Doors);
            LogicalAndFilter doorInstanceFilter = new LogicalAndFilter(familyInstanceFilter, doorCategoryFilter);
            IList<Element> doors = collector.WherePasses(doorInstanceFilter).ToElements();
            //var doors = collector.WherePasses(doorInstanceFilter);



            var mainWindow = new UserControl1(collector);
            mainWindow.ShowDialog();

            return Result.Succeeded;
        }
    }
}
