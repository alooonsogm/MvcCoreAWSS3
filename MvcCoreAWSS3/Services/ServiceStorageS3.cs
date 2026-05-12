using Amazon.S3;
using Amazon.S3.Model;
using System.Net;

namespace MvcCoreAWSS3.Services
{
    public class ServiceStorageS3
    {
        private string BucketName;
        private IAmazonS3 clienteS3;

        public ServiceStorageS3(IConfiguration configuration, IAmazonS3 clienteS3 )
        {
            this.BucketName = configuration.GetValue<string>("AWS:BucketName");
            this.clienteS3 = clienteS3;
        }

        //Metodo para subir ficheros.
        public async Task<int> UploadFileAsync(string fileName, Stream stream)
        {
            PutObjectRequest request = new PutObjectRequest
            {
                Key = fileName,
                BucketName = this.BucketName,
                InputStream = stream
            };

            PutObjectResponse response = await this.clienteS3.PutObjectAsync(request);

            if(response.HttpStatusCode == HttpStatusCode.OK )
            {
                //Aqui hariamos lo que fuera...
            }
            int code = (int)response.HttpStatusCode;
            return code;
        }

        public async Task DeleteFileAsync(string fileName)
        {
            DeleteObjectResponse response = await this.clienteS3.DeleteObjectAsync(this.BucketName, fileName);
        }

        //Metodo para recuperar todos los ficheros. Debemos indicar la version auqnue no tengamos
        public async Task<List<string>> GetFilesAsync()
        {
            ListVersionsResponse response = await this.clienteS3.ListVersionsAsync(this.BucketName);
            //Extraemos las keys (FileName), por defecto nos devuelve la ultima version.
            if(response.Versions == null )
            {
                return null;
            }
            else
            {
                List<string> ficheros = response.Versions.Select(x => x.Key).ToList();
                return ficheros;
            }
        }

        public async Task<Stream> GetPrivateFileAsync(string fileName )
        {
            GetObjectResponse response = await this.clienteS3.GetObjectAsync(this.BucketName, fileName);
            return response.ResponseStream;
        }
    }
}
