using CaPort.DB;

namespace CaPort.DB_Controllers
{
    public class CRUD
    {
        //DbCon field
        readonly DbCon _db;
        //DI DbCon into constructor
        public CRUD(DbCon db)
        {
            _db = db;
        }

        // Creating a object of Projects class
        public WebSite PJ = new WebSite();

        // create method to add entity to database
        public void CreateEntity(WebSite project)
        {
            _db.WebSites.Add(project);
            _db.SaveChanges();

        }

        // read method to get all entitys from database
        public List<WebSite> ReadEntitys()
        {
            return _db.WebSites.ToList();
        }

        // read method to get a single entity from database by id
        public WebSite? ReadSingleEntity(int id)
        {
            return _db.WebSites.FirstOrDefault(p => p.Id == id);
        }

        // update method to modify entity in database
        public string UpdateEntity(int Id, WebSite project)
        {
            if (Id != project.Id)
            {
                return "Error: Provided Id does not match the project's Id.";
            }
            var existingProject = _db.WebSites.FirstOrDefault(p => p.Id == Id);
            if (existingProject == null)
            {
                return "Error: Project not found.";
            }
            existingProject.name = project.name;
            existingProject.Image = project.Image;
            existingProject.Description = project.Description;
            existingProject.Category = project.Category;
            _db.SaveChanges();
            return "Success: Project updated.";
        }


        // delete method to remove entity from database
        public string DeleteEntity(int Id, WebSite project)
        {
            if (Id != project.Id)
            {
                return "Error: Provided Id does not match the project's Id.";
            }

            _db.WebSites.Remove(project);
            _db.SaveChanges();
            return "Success: Project removed.";
        }
    }
}

