using System;

namespace COMPASS.Tools.BarcodeReader
{
    public class QRCodeReadEventArgs : EventArgs
    {
        public QRCodeReadEventArgs(string? qRCodeData)
        {
            QRCodeData = qRCodeData;
        }

        public string? QRCodeData { get; }
    }
}
