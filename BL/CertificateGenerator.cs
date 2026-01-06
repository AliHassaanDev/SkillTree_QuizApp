using System;
using System.Text;

namespace SkillTreeProject.BL
{
    public static class CertificateGenerator
    {
        public static string GenerateSVG(string studentName, string courseName, DateTime date, string uniqueId)
        {
            string dateStr = date.ToString("MMMM dd, yyyy");

            string colorBg = "#F2F0EB";
            string colorBrown = "#967355";
            string colorBorder = "#8C6A4B";
            string colorTextMain = "#2C2C2C";
            string colorTextMuted = "#666666";

            string simpleCapPath = "M230.1,64.2l-11.6-4.2L128,26.4L37.5,60L25.9,64.2l11.6,4.2L128,102l82.8-29.3v58.6c0,2.1,1.3,4,3.3,4.8c1.9,0.8,4.1,0.3,5.5-1.3c1.4-1.5,1.8-3.7,1-5.7l-9.8-25.5l19.3-6.8L230.1,64.2z M128,91.8L51.9,64.2L128,36.5l76.1,27.7L128,91.8z M56.6,79.5v32.6c0,28.6,31.2,49.8,71.4,49.8s71.4-21.2,71.4-49.8V79.5l-12,4.3v28.2c0,23.3-27.4,37.3-59.4,37.3c-32,0-59.4-14-59.4-37.3V83.9L56.6,79.5z";
            string cleanSealPoints = "0,-45 11,-39 22,-41 30,-31 41,-30 46,-19 55,-15 56,-4 62,6 59,17 61,29 54,37 52,48 42,52 37,62 25,61 17,68 6,63 -6,63 -17,68 -25,61 -37,62 -42,52 -52,48 -54,37 -61,29 -59,17 -62,6 -56,-4 -55,-15 -46,-19 -41,-30 -30,-31 -22,-41 -11,-39";

            return $@"
<svg width='800' height='600' xmlns='http://www.w3.org/2000/svg'>
  <defs>
    <filter id='paper-texture'>
      <feTurbulence type='fractalNoise' baseFrequency='0.04' numOctaves='5' result='noise'/>
      <feDiffuseLighting light-color='{colorBg}' surfaceScale='2' result='light'>
        <feDistantLight azimuth='45' elevation='60'/>
      </feDiffuseLighting>
      <feComposite operator='in' in2='SourceGraphic'/>
    </filter>
  </defs>
  <rect width='800' height='600' fill='{colorBg}' />
  <rect x='20' y='20' width='760' height='560' fill='none' stroke='{colorBorder}' stroke-width='1' />
  <rect x='35' y='35' width='730' height='530' rx='20' ry='20' fill='none' stroke='{colorBorder}' stroke-width='3' />
  <rect x='325' y='0' width='150' height='160' fill='{colorBrown}' />
  <g transform='translate(400, 60)'>
     <g transform='scale(0.3) translate(-128, -64)'> <path d='{simpleCapPath}' fill='#fff' />
     </g>
  </g>
  <text x='400' y='125' font-family='Georgia, serif' font-size='12' fill='#fff' text-anchor='middle' letter-spacing='2' font-weight='bold'>SKILL TREE</text>
  <text x='400' y='145' font-family='Arial, sans-serif' font-size='9' fill='#e0e0e0' text-anchor='middle' font-style='italic'>Smart Learning</text>
  <text x='400' y='220' font-family='Georgia, serif' font-size='48' fill='{colorTextMain}' text-anchor='middle' letter-spacing='5' font-weight='bold'>CERTIFICATE</text>
  <text x='400' y='250' font-family='Georgia, serif' font-size='14' fill='{colorTextMain}' text-anchor='middle' letter-spacing='8'>OF COMPLETION</text>
  <text x='400' y='290' font-family='Times New Roman, serif' font-size='16' fill='{colorTextMuted}' text-anchor='middle' font-style='italic'>proudly presented to</text>
  <line x1='250' y1='300' x2='550' y2='300' stroke='{colorTextMuted}' stroke-width='0.5' opacity='0.5'/>
  <text x='400' y='350' font-family='Brush Script MT, cursive' font-size='60' fill='{colorTextMain}' text-anchor='middle'>{studentName}</text>
  <line x1='200' y1='365' x2='600' y2='365' stroke='{colorTextMuted}' stroke-width='0.5' />
  <text x='400' y='390' font-family='Times New Roman, serif' font-size='16' fill='{colorTextMuted}' text-anchor='middle' font-style='italic'>for completing the course</text>
  <text x='400' y='430' font-family='Georgia, serif' font-size='24' fill='{colorBrown}' text-anchor='middle' font-weight='bold'>{courseName}</text>
  <text x='200' y='525' font-family='Arial, sans-serif' font-size='12' fill='{colorTextMuted}' text-anchor='middle' letter-spacing='1'>DATE</text>
  <line x1='120' y1='510' x2='280' y2='510' stroke='{colorTextMain}' stroke-width='1' />
  <text x='200' y='500' font-family='Arial, sans-serif' font-size='14' fill='{colorTextMain}' text-anchor='middle'>{dateStr}</text>
  <text x='600' y='525' font-family='Arial, sans-serif' font-size='12' fill='{colorTextMuted}' text-anchor='middle' letter-spacing='1'>CODE</text>
  <line x1='520' y1='510' x2='680' y2='510' stroke='{colorTextMain}' stroke-width='1' />
  <text x='600' y='500' font-family='Arial, sans-serif' font-size='14' fill='{colorTextMain}' text-anchor='middle'>{uniqueId}</text>
  <g transform='translate(400, 530)'>
    <polygon points='{cleanSealPoints}' fill='{colorBrown}' stroke='{colorBorder}' stroke-width='2' />
    <path id='curve' d='M -32,8 A 32,32 0 0,1 32,8' fill='none' />
    <text font-family='Arial, sans-serif' font-size='9' font-weight='bold' fill='#fff' text-anchor='middle' letter-spacing='1'>
        <textPath href='#curve' startOffset='50%'>SKILL TREE</textPath>
    </text>
    <text x='0' y='5' font-family='Arial, sans-serif' font-size='22' fill='#fff' text-anchor='middle'>★</text>
  </g>
</svg>";
        }
    }
}