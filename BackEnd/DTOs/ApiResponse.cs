namespace BackEnd.DTOs.ApiResponse
{
    public class ApiResponse<T> //ApiResponse<T> là một cái hộp đựng hàng có sẵn phiếu ghi "thành công hay không" và "lời nhắn". Còn món hàng bên trong là gì thì chưa quyết định, và T chính là chỗ trống đó.
    {
        public int StatusCode { get; set; }
        public bool Status { get; set; } = true;
        public string Message { get; set; } = "";
        public T? Data { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public ApiResponse()
        {
            Status = true; // giá trị mặc định của trang thái là true
        }

    }
}