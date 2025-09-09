using Microsoft.EntityFrameworkCore;
using scaffold.DB;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace scaffold
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged

    {
        
        _1135080925Context db = new();
        
        private Lesson insertLesson = new Lesson();
        private List<Lesson> lessons;
        private Lesson insertLessons;

        public MainWindow()
        {
            InitializeComponent();
            Lessons = db.Lessons.ToList();
            Discipline = db.Disciplines.ToList();
            SelectLessons();
            DataContext = this;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        void Signal([CallerMemberName] string prop = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        public List<Lesson> Lessons
        {
            get => lessons;
            set
            {
                lessons = value;
                Signal();
            }
        }

        public Lesson InsertLessons
        {
            get => insertLessons;
            set
            {
                insertLessons = value;
                Signal();
            }
        }
        public List<Lesson> Lesson { get; set; }
        public List<Discipline> Discipline { get; set; }
        private void UpdateLesson(object sender, RoutedEventArgs e)
        {
            db.SaveChanges();
        }
        private void InsertLessonMethod(object sender, RoutedEventArgs e)
        {
            db = new _1135080925Context();
            // костыль для исключения добавления уже существующих объектов
            // в связанные таблицы
            insertLesson.Id = insertLesson.Id;
            
            // чаще должен быть вариант, что DbContext уже содержит существующие данные
            // метод Add добавляет всю иерархию объекта в отслеживание
            db.Lessons.Add(insertLesson);
            db.SaveChanges();
            insertLesson = new Lesson();
            SelectLessons();
        }

        private void SelectLessons()
        {
            var query = db.Lessons
                        .Include(s => s.IdDisciplineNavigation)
                        .ThenInclude(s=>s.IdPrepodNavigation);       
                        
            
            Lessons = query.ToList();
        }

        private void RemoveLesson(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Точно????", "Заголовок", MessageBoxButton.YesNoCancel) == MessageBoxResult.Yes)
            {
                var lesson = (sender as Button).CommandParameter as Lesson;

                db.Lessons.Remove(lesson);
                db.SaveChanges();

                SelectLessons();
            }
        }
    }
}
