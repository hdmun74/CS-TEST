using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 숫자계산
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnCal_Click(object sender, EventArgs e)
        {
            if (double.TryParse(tboxNum1.Text, out double num1) && double.TryParse(tboxNum2.Text, out double num2))
            {
                double result = 0;

                if (cboxAdd.Checked)
                {
                    result = num1 + num2;
                }
                else if (cboxSub.Checked)
                {
                    result = num1 - num2;
                }
                else if (cboxMul.Checked)
                {
                    result = num1 * num2;
                }
                else if (cboxDiv.Checked)
                {
                    if (num2 != 0)
                    {
                        result = num1 / num2;
                    }
                    else
                    {
                        tboxTotal.Text = "0으로 나눌 수 없습니다";
                        return;
                    }
                }
                else
                {
                    tboxTotal.Text = "연산자를 선택하세요";
                    return;
                }

                tboxTotal.Text = result.ToString();
            }
            else
            {
                tboxTotal.Text = "유효하지 않은 입력";
            }
        }
        private void cboxAdd_CheckedChanged(object sender, EventArgs e)
        {
            if (cboxAdd.Checked)
            {
                // 이벤트 핸들러를 잠시 제거하여 무한 재귀 방지
                cboxSub.CheckedChanged -= cboxSub_CheckedChanged;
                cboxMul.CheckedChanged -= cboxMul_CheckedChanged;
                cboxDiv.CheckedChanged -= cboxDiv_CheckedChanged;

                cboxSub.Checked = false;
                cboxMul.Checked = false;
                cboxDiv.Checked = false;

                // 이벤트 핸들러 다시 연결
                cboxSub.CheckedChanged += cboxSub_CheckedChanged;
                cboxMul.CheckedChanged += cboxMul_CheckedChanged;
                cboxDiv.CheckedChanged += cboxDiv_CheckedChanged;
            }
        }

        private void cboxSub_CheckedChanged(object sender, EventArgs e)
        {
            if (cboxSub.Checked)
            {
                cboxAdd.CheckedChanged -= cboxAdd_CheckedChanged;
                cboxMul.CheckedChanged -= cboxMul_CheckedChanged;
                cboxDiv.CheckedChanged -= cboxDiv_CheckedChanged;

                cboxAdd.Checked = false;
                cboxMul.Checked = false;
                cboxDiv.Checked = false;

                cboxAdd.CheckedChanged += cboxAdd_CheckedChanged;
                cboxMul.CheckedChanged += cboxMul_CheckedChanged;
                cboxDiv.CheckedChanged += cboxDiv_CheckedChanged;
            }
        }

        private void cboxMul_CheckedChanged(object sender, EventArgs e)
        {
            if (cboxMul.Checked)
            {
                cboxAdd.CheckedChanged -= cboxAdd_CheckedChanged;
                cboxSub.CheckedChanged -= cboxSub_CheckedChanged;
                cboxDiv.CheckedChanged -= cboxDiv_CheckedChanged;

                cboxAdd.Checked = false;
                cboxSub.Checked = false;
                cboxDiv.Checked = false;

                cboxAdd.CheckedChanged += cboxAdd_CheckedChanged;
                cboxSub.CheckedChanged += cboxSub_CheckedChanged;
                cboxDiv.CheckedChanged += cboxDiv_CheckedChanged;
            }
        }

        private void cboxDiv_CheckedChanged(object sender, EventArgs e)
        {
            if (cboxDiv.Checked)
            {
                cboxAdd.CheckedChanged -= cboxAdd_CheckedChanged;
                cboxSub.CheckedChanged -= cboxSub_CheckedChanged;
                cboxMul.CheckedChanged -= cboxMul_CheckedChanged;

                cboxAdd.Checked = false;
                cboxSub.Checked = false;
                cboxMul.Checked = false;

                cboxAdd.CheckedChanged += cboxAdd_CheckedChanged;
                cboxSub.CheckedChanged += cboxSub_CheckedChanged;
                cboxMul.CheckedChanged += cboxMul_CheckedChanged;
            }
        }

    }
}
