using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using openCV;
using System.Drawing.Imaging;
using System.Threading;
using histogram;

namespace DIP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        IplImage image1;        //original image
        IplImage img;           //processed image
        IplImage grayImage;
        bool grayImageReady = false;
        Bitmap bmp;

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.FileName = "";

            openFileDialog1.Filter = "JPEG|*JPG|Bitmap|*.bmp|All|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    image1 = cvlib.CvLoadImage(openFileDialog1.FileName, cvlib.CV_LOAD_IMAGE_COLOR);
                    CvSize size = new CvSize(pictureBox1.Width, pictureBox1.Height);
                    IplImage resized_image = cvlib.CvCreateImage(size, image1.depth, image1.nChannels);
                    cvlib.CvResize(ref image1, ref resized_image, cvlib.CV_INTER_LINEAR);

                    pictureBox1.Image = (Image)resized_image;
                  

                    //pictureBox1.BackgroundImage = (Image)imageurl;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }

        private void redToolStripMenuItem_Click(object sender, EventArgs e)
        {
            img = cvlib.CvCreateImage(new CvSize(image1.width,image1.height), image1.depth, image1.nChannels);

            int srcAdd = image1.imageData.ToInt32();
            int dstAdd = img.imageData.ToInt32();

            unsafe
            {
                int srcIndex, dstIndex;

                for (int r =0; r < img.height; r++)
                    for(int c =0; c < img.width; c++)
                    {
                        srcIndex = dstIndex = (img.width * r * img.nChannels) + (c * img.nChannels);

                        *(byte*)(dstAdd + dstIndex + 0) = 0; // Blue
                        *(byte*)(dstAdd + dstIndex + 1) = 0; // Green
                        *(byte*)(dstAdd + dstIndex + 2) = *(byte*)(srcAdd + srcIndex + 2); // Red
                    }
            }

            CvSize size = new CvSize(pictureBox2.Width, pictureBox2.Height);
            IplImage resized_image = cvlib.CvCreateImage(size, img.depth, img.nChannels);
            cvlib.CvResize(ref img, ref resized_image, cvlib.CV_INTER_LINEAR);

            pictureBox2.BackgroundImage = (System.Drawing.Image)resized_image;
        }

        private void greenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            img = cvlib.CvCreateImage(new CvSize(image1.width, image1.height), image1.depth, image1.nChannels);

            int srcAdd = image1.imageData.ToInt32();
            int dstAdd = img.imageData.ToInt32();

            unsafe
            {
                int srcIndex, dstIndex;

                for (int r = 0; r < img.height; r++)
                    for (int c = 0; c < img.width; c++)
                    {
                        srcIndex = dstIndex = (img.width * r * img.nChannels) + (c * img.nChannels);

                        *(byte*)(dstAdd + dstIndex + 0) = 0; // Blue
                        *(byte*)(dstAdd + dstIndex + 1) = *(byte*)(srcAdd + srcIndex + 1); // Green
                        *(byte*)(dstAdd + dstIndex + 2) = 0; // Red
                    }
            }

            CvSize size = new CvSize(pictureBox2.Width, pictureBox2.Height);
            IplImage resized_image = cvlib.CvCreateImage(size, img.depth, img.nChannels);
            cvlib.CvResize(ref img, ref resized_image, cvlib.CV_INTER_LINEAR);

            pictureBox2.BackgroundImage = (System.Drawing.Image)resized_image;
        }

        private void blueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            img = cvlib.CvCreateImage(new CvSize(image1.width, image1.height), image1.depth, image1.nChannels);

            int srcAdd = image1.imageData.ToInt32();
            int dstAdd = img.imageData.ToInt32();

            unsafe
            {
                int srcIndex, dstIndex;

                for (int r = 0; r < img.height; r++)
                    for (int c = 0; c < img.width; c++)
                    {
                        srcIndex = dstIndex = (img.width * r * img.nChannels) + (c * img.nChannels);

                        *(byte*)(dstAdd + dstIndex + 0) = *(byte*)(srcAdd + srcIndex + 0); // Blue
                        *(byte*)(dstAdd + dstIndex + 1) = 0; // Green
                        *(byte*)(dstAdd + dstIndex + 2) = 0; // Red
                    }
            }

            CvSize size = new CvSize(pictureBox2.Width, pictureBox2.Height);
            IplImage resized_image = cvlib.CvCreateImage(size, img.depth, img.nChannels);
            cvlib.CvResize(ref img, ref resized_image, cvlib.CV_INTER_LINEAR);

            pictureBox2.BackgroundImage = (System.Drawing.Image)resized_image;
        }

        private void histToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bmp = (Bitmap)pictureBox2.Image;
            Bitmap h = Histogram.CreateHistogram(bmp, false);
            pictureBox3.Image = h;
        }

        private void convertToGrayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bmp = new Bitmap(pictureBox1.Image);

            int width = bmp.Width;
            int height = bmp.Height;

            Color p;        //store pixel value

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    p = bmp.GetPixel(x, y);

                    int a = p.A;    //Alpha (transparency)
                    int r = p.R;    //Red
                    int g = p.G;    //Green
                    int b = p.B;    //Blue

                    int avg = (r + g + b) / 3;  

                    bmp.SetPixel(x, y, Color.FromArgb(a, avg, avg, avg));

                }
            }
            pictureBox3.Image = bmp;

            //grayImage = img;
            grayImageReady = true;
        }

        private void analysisToolStripMenuItem_Click(object sender, EventArgs e)  { }

        private void histogramToolStripMenuItem_Click(object sender, EventArgs e) { }

        private void histoGramToolStripMenuItem_Click_2(object sender, EventArgs e)
        {
            if (!grayImageReady)
            {
                MessageBox.Show("Convert to grayscale first");
                return;
            }

            try
            {
                Bitmap originalBmp = new Bitmap(pictureBox3.Image);

                Bitmap targetBmp = new Bitmap(originalBmp.Width, originalBmp.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);

                using (Graphics g = Graphics.FromImage(targetBmp))
                {
                    g.DrawImage(originalBmp, new Rectangle(0, 0, targetBmp.Width, targetBmp.Height));
                }

                Bitmap h = histogram.Histogram.CreateHistogram(targetBmp, true);

                pictureBox4.Image = h;


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void histogramEqualizationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bitmap bmpImg = new Bitmap(pictureBox3.Image);
            Bitmap newImage = new Bitmap(bmpImg.Width, bmpImg.Height);
            int width = bmpImg.Width;
            int height = bmpImg.Height;


            //////////////Calculate N(i)//////////////
            int[] ni_Red = new int[256];
            int[] ni_Green = new int[256];
            int[] ni_Blue = new int[256];

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    Color pixelColor = bmpImg.GetPixel(i, j);

                    ni_Red[pixelColor.R]++;
                    ni_Green[pixelColor.G]++;
                    ni_Blue[pixelColor.B]++;
                }
            }

            //////////////Calculate P(i)//////////////
            decimal[] prob_ni_Red = new decimal[256];
            decimal[] prob_ni_Green = new decimal[256];
            decimal[] prob_ni_Blue = new decimal[256];

            for (int i = 0; i < 256; i++)
            {
                prob_ni_Red[i] = (decimal)ni_Red[i] / (decimal)(width * height);
                prob_ni_Green[i] = (decimal)ni_Green[i] / (decimal)(width * height);
                prob_ni_Blue[i] = (decimal)ni_Blue[i] / (decimal)(width * height);
            }

            //////////////Calculate CDF(i)//////////////
            decimal[] cdf_Red = new decimal[256];
            decimal[] cdf_Green = new decimal[256];
            decimal[] cdf_Blue = new decimal[256];

            cdf_Red[0] = prob_ni_Red[0];
            cdf_Green[0] = prob_ni_Green[0];
            cdf_Blue[0] = prob_ni_Blue[0];

            for (int i = 1; i < 256; i++)
            {
                cdf_Red[i] = prob_ni_Red[i] + cdf_Red[i - 1];
                cdf_Green[i] = prob_ni_Green[i] + cdf_Green[i - 1];
                cdf_Blue[i] = prob_ni_Blue[i] + cdf_Blue[i - 1];
            }

            //////////////Calculate CDF(L-1)//////////////
            int red, green, blue;
            int constant = 255;

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    Color pixelColor = bmpImg.GetPixel(i, j);

                    red = (int)(cdf_Red[pixelColor.R] * constant);
                    green = (int)(cdf_Green[pixelColor.G] * constant);
                    blue = (int)(cdf_Blue[pixelColor.B] * constant);

                    Color newColor = Color.FromArgb(red, green, blue);
                    newImage.SetPixel(i, j, newColor);
                }
            }

            pictureBox5.Image = (Image)newImage;

            try
            {
                Bitmap targetBmp = new Bitmap(newImage.Width, newImage.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                using (Graphics g = Graphics.FromImage(targetBmp))
                {
                    g.DrawImage(newImage, new Rectangle(0, 0, targetBmp.Width, targetBmp.Height));
                }

                Bitmap h = histogram.Histogram.CreateHistogram(targetBmp, true);
                pictureBox6.Image = h;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        ////////////////// Negative Filter //////////////////
        private void negativeFilterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Please open an image first.");
                return;
            }

            Bitmap bmpImg = new Bitmap(pictureBox1.Image);
            int width = bmpImg.Width;
            int height = bmpImg.Height;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color P = bmpImg.GetPixel(x, y);

                    int R = 255 - P.R;
                    int G = 255 - P.G;
                    int B = 255 - P.B;

                    bmpImg.SetPixel(x, y, Color.FromArgb(R, G, B));
                }
            }
            pictureBox7.Image = bmpImg;
        }

        //////////////// Brightness Adjustment //////////
        private void brightnessAdjustmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Please open an image first.");
                return;
            }

            Bitmap bmpImg = new Bitmap(pictureBox1.Image);
            int width = bmpImg.Width;
            int height = bmpImg.Height;
            int brightnessValue = 50; // Adjust this value for brightness

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color P = bmpImg.GetPixel(x, y);

                    int R = Math.Min(255, Math.Max(0, P.R + brightnessValue));
                    int G = Math.Min(255, Math.Max(0, P.G + brightnessValue));
                    int B = Math.Min(255, Math.Max(0, P.B + brightnessValue));

                    bmpImg.SetPixel(x, y, Color.FromArgb(R, G, B));
                }
            }
            pictureBox8.Image = bmpImg;

        }      

    }
}
