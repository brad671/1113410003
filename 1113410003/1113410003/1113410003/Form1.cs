using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _1113410003  
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            
            clbHobby.Items.Add("打遊戲");
            clbHobby.Items.Add("看影片");
            clbHobby.Items.Add("睡覺");

           
            cbCountry.Items.Add("本國籍");
            cbCountry.Items.Add("外國籍");
            cbCountry.SelectedIndex = 0; 
        }

       
        private void btnAddHobby_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNewHobby.Text))
            {
                clbHobby.Items.Add(txtNewHobby.Text);
                txtNewHobby.Clear();
            }
         }
        
       
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("請輸入【姓名】！", "資料遺漏");
                return;
            }
            if (!rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("請選擇【性別】！", "資料遺漏");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("請輸入【電話號碼】！", "資料遺漏");
                return;
            }

            
            string gender = rbMale.Checked ? "男" : "女";

            
            string selectedHobbies = "";
            foreach (var item in clbHobby.CheckedItems)
            {
                selectedHobbies += item.ToString() + " ";
            }

            
            string info = "====== 學生/員工基本資料 ======\r\n";
            info += $"姓名：{txtName.Text}\r\n";
            info += $"性別：{gender}\r\n";
            info += $"出生日期：{dtpBirthday.Value.ToShortDateString()}\r\n";
            info += $"入職日期：{dtpEntryDate.Value.ToShortDateString()}\r\n";
            info += $"國籍：{cbCountry.SelectedItem}\r\n";
            info += $"興趣：{(string.IsNullOrEmpty(selectedHobbies) ? "未選擇" : selectedHobbies)}\r\n";
            info += $"電話：{txtPhone.Text}\r\n";
            info += $"地址：{txtAddress.Text}\r\n";
            info += $"Email：{txtEmail.Text}\r\n";
            info += $"備註：\r\n{txtMemo.Text}\r\n";
            info += "===============================";

            
            txtDisplay.Text = info;
        }
    }
}