using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OrganizationProfile
{
    public partial class frmRegistration : Form
    {

        private string _FullName;
        private int _Age;
        private long _ContactNo;
        private long _StudentNo;

        public frmConfirmation frm;

        public frmRegistration()
        {
            InitializeComponent();
            frm = new frmConfirmation();
        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {
            var listOfProgram = new string[]
            {
                "BS Information Technology",
                "BS Computer Science",
                "BS Information Systems",
                "BS in Accountancy",
                "BS in Hospitality Management",
                "BS in Tourism management"
            };

            foreach (var program in listOfProgram)
            {
                cbPrograms.Items.Add(program);
            }

            var listOfGender = new string[]
            {
                "Male",
                "Female"
            };

            foreach (var gender in listOfGender)
            {
                cbGender.Items.Add(gender);
            }
        }

        public long StudentNumber(string studNum)
        {
            _StudentNo = long.Parse(studNum);
            return _StudentNo;
        }

        public long ContactNo(string Contact)
        {
            if (Regex.IsMatch(Contact, @"^[0-9]{10,11}$"))
            {
                _ContactNo = long.Parse(Contact);
            }
            else
            {
                throw new FormatException("Contact number must be 10-11 digits.");
            }

            return _ContactNo;
        }

        public string FullName(string LastName, string FirstName, string MiddleInitial)
        {
            if (Regex.IsMatch(LastName, @"^[a-zA-Z]+$") || Regex.IsMatch(FirstName, @"^[a-zA-Z]+$") || Regex.IsMatch(MiddleInitial, @"^[a-zA-Z]+$"))
            {
                _FullName = LastName + ", " + FirstName + ", " + MiddleInitial;
            }
            else
            {
                throw new ArgumentNullException("Name fields must contain only letters and cannot be null.");
            }

            return _FullName;
        }

        public int Age(string age)
        {
            if (Regex.IsMatch(age, @"^[0-9]{1,3}$"))
            {
                _Age = Int32.Parse(age);
            }
            else
            {
                throw new FormatException("Age must be 1-3 digits.");
            }

            return _Age;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                StudentInformationClass.SetFullName = FullName(txtLastName.Text, txtFirstName.Text, txtMiddleInitial.Text);
                StudentInformationClass.SetStudentNo = (int) StudentNumber(txtStudentNumber.Text);
                StudentInformationClass.SetProgram = cbPrograms.Text;
                StudentInformationClass.SetGender = cbGender.Text;
                StudentInformationClass.SetContactNo = (int) ContactNo(txtContactNumber.Text);
                StudentInformationClass.SetAge = Age(txtAge.Text).ToString();
                StudentInformationClass.SetBirthday = dateTimePickerBirthday.Text;

                frm.ShowDialog();
            }
            catch(FormatException fe)
            {
                MessageBox.Show(fe.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentNullException ane)
            {
                MessageBox.Show(ane.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OverflowException ofe)
            {
                MessageBox.Show(ofe.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IndexOutOfRangeException iore)
            {
                MessageBox.Show(iore.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
