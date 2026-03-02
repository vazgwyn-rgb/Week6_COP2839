namespace ClassSchedule.Models.DataLayer
{
    public class ClassScheduleUnitOfWork : IClassScheduleUnitOfWork
    {
        private ClassScheduleContext context;

        private Repository<Class> classData;
        private Repository<Teacher> teacherData;
        private Repository<Day> dayData;

        public ClassScheduleUnitOfWork(ClassScheduleContext ctx)
        {
            context = ctx;

        }
        public Repository<Class> Classes
        {
            get
            {
                if (classData == null) 
                    classData = new Repository<Class> (context);
                return classData;
            }
        }
        public Repository<Teacher> Teachers
        {
            get
            {
                if (teacherData == null)
                    teacherData = new Repository<Teacher> (context);
                return teacherData;
            }
        }
        public Repository<Day> Days
        {
            get
            {
                if(dayData == null)
                    dayData = new Repository<Day> (context);
                return dayData;
            }
        }
        public void Save() => context.SaveChanges();
    }
}
