
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Text.Json;
using ClinicAppointmentSystem3.Models;
using System.Text.Json.Serialization;

namespace ClinicAppointmentSystem3.Services
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public string Specialization { get; set; } = "";
        public string Gender { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
    }
    public class PatientDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
    }
    public class CreatePatientRequest
    {
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
    }

    public class UpdatePatientRequest
    {
        public string FullName { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
    }
    public class CreateDoctorRequest
    {
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Specialization { get; set; } = "";
        public string Gender { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
    }

    public class UpdateDoctorRequest
    {
        public string FullName { get; set; } = "";
        public string Specialization { get; set; } = "";
        public string Gender { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
    }

    public class DoctorScheduleDto
    {
        public int Id { get; set; }
        public DayOfWeek Day { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class SaveDoctorScheduleRequest
    {
        public DayOfWeek Day { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class AppointmentDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = "";
        public int DoctorUserId { get; set; }
        public string DoctorName { get; set; } = "";
        public DateTime AppointmentDate { get; set; }
        public string Reason { get; set; } = "";
        public string Status { get; set; } = "";
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public int? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Role { get; set; }
        public string? Token { get; set; }
    }

    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        public string? Token { get; private set; }

        public ApiClient()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7025/")
            };
        }

        public async Task<LoginResponse?> LoginAsync( string username, string password)
        {
            var request = new { username, password };

            var response = await _httpClient.PostAsJsonAsync ("api/users/login", request);

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content
                .ReadFromJsonAsync<LoginResponse>();

            if (result == null ||
                !result.Success ||
                string.IsNullOrWhiteSpace(result.Token))
                return null;

            Token = result.Token;

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);

            return result;
        }

        public void SetToken(string token)
        {
            Token = token;

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        public void Logout()
        {
            Token = null;

            _httpClient.DefaultRequestHeaders.Authorization = null;
        }


        public async Task<string?> RegisterPatientAsync( string fullName, string username, string password,int age, string gender,string phone,string email)
        {
            var request = new { fullName, username, password, age, gender, phone, email };

            var response = await _httpClient.PostAsJsonAsync("api/users/register", request);

            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }

        public async Task<List<PatientDto>> GetPatientsAsync()
        {
            var response = await _httpClient.GetAsync("api/patients");

            if (!response.IsSuccessStatusCode)
                throw new Exception(await ReadErrorAsync(response));

            return await response.Content.ReadFromJsonAsync<List<PatientDto>>()  ?? new List<PatientDto>();
        }

        public async Task<List<Patient>> GetAllPatientsAsync()
        {
            var response = await _httpClient.GetAsync("api/patients");

            if (!response.IsSuccessStatusCode)
                throw new Exception(await ReadErrorAsync(response));

            return await response.Content .ReadFromJsonAsync<List<Patient>>() ?? new List<Patient>();
        }
        public async Task<string?> CreatePatientAsync(
    CreatePatientRequest patient)
        {
            var response = await _httpClient.PostAsJsonAsync( "api/users/register", patient);

            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }

        public async Task<string?> UpdatePatientAsync(
            int id,
            UpdatePatientRequest patient)
        {
            var response = await _httpClient.PutAsJsonAsync( $"api/patients/{id}", patient);

            return response.IsSuccessStatusCode ? null  : await ReadErrorAsync(response);
        }

        public async Task<string?> DeletePatientAsync(int id)
        {
            var response = await _httpClient.DeleteAsync( $"api/patients/{id}");

            return response.IsSuccessStatusCode ? null  : await ReadErrorAsync(response);
        }
        public async Task<List<DoctorDto>> GetDoctorsAsync()
        {
            var response = await _httpClient.GetAsync("api/doctors");

            if (!response.IsSuccessStatusCode)
                throw new Exception(await ReadErrorAsync(response));

            return await response.Content.ReadFromJsonAsync<List<DoctorDto>>() ?? new List<DoctorDto>();
        }

        public async Task<List<Doctor>> GetAllDoctorsAsync()
        {
            var response = await _httpClient.GetAsync("api/doctors");

            if (!response.IsSuccessStatusCode)
                throw new Exception(await ReadErrorAsync(response));

            return await response.Content .ReadFromJsonAsync<List<Doctor>>() ?? new List<Doctor>();
        }

        public async Task<string?> CreateDoctorAsync( CreateDoctorRequest doctor)
        {
            var response = await _httpClient.PostAsJsonAsync( "api/users/doctors", doctor);

            return response.IsSuccessStatusCode  ? null : await ReadErrorAsync(response);
        }
        public async Task<string?> UpdateDoctorAsync( int id, UpdateDoctorRequest doctor)
        {
            var response = await _httpClient.PutAsJsonAsync( $"api/doctors/{id}", doctor);

            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }

        public async Task<string?> DeleteDoctorAsync(int id)
        {
            var response = await _httpClient.DeleteAsync( $"api/doctors/{id}");

            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }

        public async Task<List<DoctorScheduleDto>> GetMyScheduleAsync()
        {
            var response = await _httpClient.GetAsync("api/doctor-availability/my");

            if (!response.IsSuccessStatusCode)
                throw new Exception(await ReadErrorAsync(response));

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters =
        {
            new JsonStringEnumConverter()
        }
            };

            return await response.Content .ReadFromJsonAsync<List<DoctorScheduleDto>>(jsonOptions) ?? new List<DoctorScheduleDto>();
        }
        public async Task<string?> SaveScheduleAsync(
            SaveDoctorScheduleRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/doctor-availability", request);

            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }

        public async Task<string?> DeleteScheduleAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/doctor-availability/{id}");

            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        } 

        public async Task<List<DoctorDto>> GetAvailableDoctorsAsync( DateTime appointmentDate)
        {
            string date = Uri.EscapeDataString( appointmentDate.ToString("yyyy-MM-ddTHH:mm:ss"));

            var response = await _httpClient.GetAsync( $"api/available-doctors?appointmentDate={date}");

            if (!response.IsSuccessStatusCode)
                throw new Exception(await ReadErrorAsync(response));

            return await response.Content .ReadFromJsonAsync<List<DoctorDto>>() ?? new List<DoctorDto>();
        }

        public async Task<string?> CreateAppointmentAsync(int doctorUserId, DateTime appointmentDate,string reason)
        {
            var request = new { doctorUserId, appointmentDate,reason };

            var response = await _httpClient.PostAsJsonAsync( "api/appointments", request);

            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }

        public async Task<List<AppointmentDto>> GetMyAppointmentsAsync()
        {
            var response = await _httpClient.GetAsync( "api/appointments/my");

            if (!response.IsSuccessStatusCode)
                throw new Exception(await ReadErrorAsync(response));

            return await response.Content.ReadFromJsonAsync<List<AppointmentDto>>() ?? new List<AppointmentDto>();
        }

        public async Task<List<AppointmentDto>> GetDoctorAppointmentsAsync()
        {
            var response = await _httpClient.GetAsync( "api/appointments/doctor");

            if (!response.IsSuccessStatusCode)
                throw new Exception(await ReadErrorAsync(response));

            return await response.Content .ReadFromJsonAsync<List<AppointmentDto>>() ?? new List<AppointmentDto>();
        }

        public async Task<List<AppointmentDto>> GetAllAppointmentsAsync()
        {
            var response = await _httpClient.GetAsync( "api/appointments");

            if (!response.IsSuccessStatusCode)
                throw new Exception(await ReadErrorAsync(response));

            return await response.Content .ReadFromJsonAsync<List<AppointmentDto>>() ?? new List<AppointmentDto>();
        }

        public async Task<string?> UpdateAppointmentStatusAsync( int appointmentId,string status)
        {
            var request = new { status };

            var response = await _httpClient.PatchAsJsonAsync( $"api/appointments/{appointmentId}/status", request);

            return response.IsSuccessStatusCode  ? null : await ReadErrorAsync(response);
        }

        public async Task<string?> CancelAppointmentAsync(int appointmentId)
        {
            var response = await _httpClient.PatchAsync( $"api/appointments/{appointmentId}/cancel", null);

            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }

        public async Task<string?> CancelAppointmentByStaffAsync( int appointmentId)
        {
            var response = await _httpClient.PatchAsync( $"api/appointments/{appointmentId}/staff-cancel", null);

            return response.IsSuccessStatusCode  ? null : await ReadErrorAsync(response);
        }

        public async Task<string?> RescheduleAppointmentByPatientAsync( int appointmentId, DateTime newAppointmentDate)
        {
            var request = new  { appointmentDate = newAppointmentDate };

            var response = await _httpClient.PatchAsJsonAsync( $"api/appointments/{appointmentId}/reschedule", request);

            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }

        public async Task<string?> RescheduleAppointmentByStaffAsync(int appointmentId, DateTime newAppointmentDate)
        {
            var request = new {  appointmentDate = newAppointmentDate };

            var response = await _httpClient.PatchAsJsonAsync( $"api/appointments/{appointmentId}/staff-reschedule", request);

            return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response);
        }

        private static async Task<string> ReadErrorAsync( HttpResponseMessage response)
        {
            string body = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(body))
                return $"Request failed: {(int)response.StatusCode}";

            try
            {
                using var document = JsonDocument.Parse(body);

                if (document.RootElement.TryGetProperty(
                    "message", out var message))
                    return message.GetString() ?? body;

                if (document.RootElement.TryGetProperty(
                    "Message", out message))
                    return message.GetString() ?? body;
            }
            catch (JsonException)
            {

            }

            return body;
        }
    }
}
