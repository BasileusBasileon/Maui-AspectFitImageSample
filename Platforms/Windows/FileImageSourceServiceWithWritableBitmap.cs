using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Graphics.Imaging;
using Microsoft.UI.Xaml.Media.Imaging;
using WImageSource = Microsoft.UI.Xaml.Media.ImageSource;

namespace Maui_AspectFitImageSample.Images
{
	public class FileImageSourceServiceWithWritableBitmap : ImageSourceService, IImageSourceService<IFileImageSource>
	{
		public override Task<IImageSourceServiceResult<WImageSource>?> GetImageSourceAsync
			(IImageSource imageSource, float scale = 1, CancellationToken cancellationToken = default) =>
			GetImageSourceAsync((IFileImageSource)imageSource, scale, cancellationToken);

		public async Task<IImageSourceServiceResult<WImageSource>?> GetImageSourceAsync
			(IFileImageSource imageSource, float scale = 1, CancellationToken cancellationToken = default)
		{
			WriteableBitmap? writeableBitmap = null;
			await using (Stream imageStream = await FileSystem.Current.OpenAppPackageFileAsync(imageSource.File))
			{
				BitmapDecoder bitmapDecoder = await BitmapDecoder.CreateAsync(imageStream.AsRandomAccessStream());

				BitmapTransform dummyTransform = new();
				PixelDataProvider pixelDataProvider =
					await bitmapDecoder.GetPixelDataAsync(BitmapPixelFormat.Bgra8,
						BitmapAlphaMode.Premultiplied, dummyTransform,
						ExifOrientationMode.RespectExifOrientation,
						ColorManagementMode.ColorManageToSRgb);
				byte[] pixelData = pixelDataProvider.DetachPixelData();

				writeableBitmap = new WriteableBitmap(
					(int)bitmapDecoder.OrientedPixelWidth,
					(int)bitmapDecoder.OrientedPixelHeight);

				await using (Stream pixelStream = writeableBitmap.PixelBuffer.AsStream())
				{
					await pixelStream.WriteAsync(pixelData, 0, pixelData.Length);
				}
			}

			return new ImageSourceServiceResult(writeableBitmap);
		}
	}
}