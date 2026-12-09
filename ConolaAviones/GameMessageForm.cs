using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirTrafficSimForms
{
    // =====================================================================
    // Big coloured message used in the whole program instead of MessageBox (Emma).
    // Use it like this:  new GameMessageForm().ShowError("The speed must be greater than 0.");
    // =====================================================================
    // AI NOTE: written with Claude (Anthropic). Prompt: "make all the messages of the program clearer". Reviewed by Emma.
    public partial class GameMessageForm : Form
    {
        public GameMessageForm()
        {
            InitializeComponent();
        }

        // Writes the message and adapts the height of the form to the text.
        // bigText "" hides the big line. If playAgain, the Play again button returns DialogResult.Retry.
        public void SetMessage(string title, string subtitle, string text, string bigText, Color color, string buttonText, bool playAgain)
        {
            labelTitle.Text = title;
            labelSubtitle.Text = subtitle;

            // Without subtitle the coloured top is smaller
            if (subtitle == "")
            {
                labelSubtitle.Visible = false;
                panelHeader.Height = 105;
            }
            labelText.Top = panelHeader.Bottom + 22;
            labelText.Text = text;
            labelBig.Text = bigText;
            labelBig.ForeColor = Color.White;
            panelHeader.BackColor = color;
            OkBtn.Text = buttonText;
            OkBtn.BackColor = color;

            labelText.Height = labelText.GetPreferredSize(new Size(labelText.Width, 0)).Height;
            int bottom = labelText.Bottom + 20;

            labelBig.Visible = bigText != "";
            if (labelBig.Visible)
            {
                labelBig.Top = bottom;
                bottom = labelBig.Bottom + 20;
            }

            PlayAgainBtn.Top = bottom;
            OkBtn.Top = bottom;
            PlayAgainBtn.Visible = playAgain;
            if (!playAgain)
            {
                OkBtn.Left = (this.ClientSize.Width - OkBtn.Width) / 2;
            }

            this.ClientSize = new Size(this.ClientSize.Width, OkBtn.Bottom + 25);
        }

        // Turns the two buttons into a question: the main button returns DialogResult.Yes
        // and the other one DialogResult.No. Call it after SetMessage(..., true).
        public void SetQuestion(string yesText, string noText)
        {
            OkBtn.Text = yesText;
            OkBtn.DialogResult = DialogResult.Yes;
            PlayAgainBtn.Text = noText;
            PlayAgainBtn.DialogResult = DialogResult.No;
            this.CancelButton = PlayAgainBtn;
        }

        // ----- Short ways to show the usual messages (light colours) -----

        // Shows an error: something the user must correct.
        public void ShowError(string text)
        {
            SetMessage("Error", "", text, "", Color.Firebrick, "OK", false);
            UseLightTheme();
            ShowDialog();
        }

        // Shows a warning: something to be careful with.
        public void ShowWarning(string title, string text)
        {
            SetMessage(title, "", text, "", Color.DarkOrange, "OK", false);
            UseLightTheme();
            ShowDialog();
        }

        // Shows that something went well.
        public void ShowSuccess(string text)
        {
            SetMessage("Success", "", text, "", Color.ForestGreen, "OK", false);
            UseLightTheme();
            ShowDialog();
        }

        // Shows information.
        public void ShowInfo(string title, string text)
        {
            SetMessage(title, "", text, "", Color.RoyalBlue, "OK", false);
            UseLightTheme();
            ShowDialog();
        }

        // Asks a question. Returns DialogResult.Yes if the user presses yesText.
        public DialogResult ShowQuestion(string title, string text, string yesText, string noText)
        {
            SetMessage(title, "", text, "", Color.RoyalBlue, yesText, true);
            SetQuestion(yesText, noText);
            UseLightTheme();
            return ShowDialog();
        }


        Color accent = Color.RoyalBlue; // colour of the message in the professional look
        string icon = "i";             // symbol inside the circle
        int footerTop;                 // where the grey part with the buttons starts

        // Professional look for the messages of the normal program: white window with a thin coloured line
        // on top, a round icon, the title and the text, and the buttons in a grey bar at the bottom.
        // (The game keeps the big style.)
        public void UseLightTheme()
        {
            int width = 440;
            accent = panelHeader.BackColor;
            icon = "i";
            if (accent == Color.Firebrick)
            {
                icon = "\u2716";
            }
            else if (accent == Color.ForestGreen)
            {
                icon = "\u2714";
            }
            else if (accent == Color.DarkOrange)
            {
                icon = "!";
            }
            if (OkBtn.DialogResult == DialogResult.Yes)
            {
                // A question: "?" if it is normal, "!" if it warns about a problem
                icon = "?";
                if (accent == Color.Firebrick || accent == Color.DarkOrange)
                {
                    icon = "!";
                }
            }

            // Title without symbols and with only the first letter in capitals
            string title = labelTitle.Text.Trim();
            while (title.Length > 0 && !char.IsLetter(title[0]))
            {
                title = title.Substring(1).Trim();
            }
            if (title.Length > 1)
            {
                title = title.Substring(0, 1).ToUpper() + title.Substring(1).ToLower();
            }

            // The subtitle goes as the first line of the text
            string text = labelText.Text;
            if (labelSubtitle.Text != "")
            {
                text = labelSubtitle.Text + "\n\n" + text;
            }

            panelHeader.Visible = false;
            this.BackColor = Color.White;
            this.ClientSize = new Size(width, this.ClientSize.Height);

            // The title is moved out of the coloured top, next to the icon
            labelTitle.Parent = this;
            labelTitle.Text = title;
            labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(30, 30, 40);
            labelTitle.BackColor = Color.White;
            labelTitle.TextAlign = ContentAlignment.MiddleLeft;
            labelTitle.Location = new Point(78, 22);
            labelTitle.Size = new Size(width - 100, 28);

            labelText.Text = text;
            labelText.Font = new Font("Segoe UI", 10F);
            labelText.ForeColor = Color.FromArgb(85, 85, 95);
            labelText.Location = new Point(80, 54);
            labelText.Width = width - 104;
            labelText.Height = labelText.GetPreferredSize(new Size(labelText.Width, 0)).Height;
            int bottom = Math.Max(labelText.Bottom, 70) + 18;

            if (labelBig.Visible)
            {
                labelBig.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                labelBig.ForeColor = accent;
                labelBig.TextAlign = ContentAlignment.MiddleLeft;
                labelBig.Location = new Point(78, bottom - 8);
                labelBig.Size = new Size(width - 100, 32);
                bottom = labelBig.Bottom + 14;
            }

            PlaceButtons(width, bottom);

            this.Paint -= new PaintEventHandler(DrawProfessionalLook);
            this.Paint += new PaintEventHandler(DrawProfessionalLook);
        }

        // Puts the buttons on the right of the grey bar that starts at y = top.
        private void PlaceButtons(int width, int top)
        {
            footerTop = top;
            Font buttonFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            OkBtn.Font = buttonFont;
            OkBtn.Size = new Size(120, 32);
            OkBtn.BackColor = accent;
            OkBtn.Location = new Point(width - 16 - OkBtn.Width, top + 12);

            PlayAgainBtn.Font = buttonFont;
            PlayAgainBtn.Size = new Size(120, 32);
            PlayAgainBtn.Location = new Point(OkBtn.Left - 8 - PlayAgainBtn.Width, OkBtn.Top);
            PlayAgainBtn.BackColor = Color.White;
            PlayAgainBtn.ForeColor = Color.FromArgb(50, 50, 60);
            PlayAgainBtn.FlatAppearance.BorderColor = Color.Silver;
            PlayAgainBtn.FlatAppearance.MouseOverBackColor = Color.WhiteSmoke;

            this.ClientSize = new Size(width, OkBtn.Bottom + 12);
            this.Invalidate();
        }

        // Draws the coloured line on top, the round icon and the grey bar of the buttons (sender is unused).
        private void DrawProfessionalLook(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            g.FillRectangle(new SolidBrush(accent), 0, 0, this.ClientSize.Width, 4);

            g.FillEllipse(new SolidBrush(accent), 24, 20, 38, 38);
            Font iconFont = new Font("Segoe UI", 14F, FontStyle.Bold);
            SizeF size = g.MeasureString(icon, iconFont);
            g.DrawString(icon, iconFont, Brushes.White, 43 - size.Width / 2, 39 - size.Height / 2);

            g.FillRectangle(new SolidBrush(Color.FromArgb(245, 246, 248)), 0, footerTop, this.ClientSize.Width, this.ClientSize.Height - footerTop);
            g.DrawLine(new Pen(Color.FromArgb(225, 228, 232)), 0, footerTop, this.ClientSize.Width, footerTop);
        }

        // Shows a picture between the text and the buttons (for example a chart). Call it last.
        public void SetPicture(Bitmap picture)
        {
            PictureBox box = new PictureBox();
            box.Image = picture;
            box.Size = picture.Size;

            // The window gets wider if the picture needs it
            int width = Math.Max(this.ClientSize.Width, picture.Width + 40);
            box.Location = new Point((width - picture.Width) / 2, footerTop);
            this.Controls.Add(box);

            PlaceButtons(width, box.Bottom + 16);
        }
    }
}
