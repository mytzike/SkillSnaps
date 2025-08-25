using System.Net.Http.Json;
using SkillSnaps.Shared.Models;

/// <summary>
/// Service for performing CRUD operations on Project entities via HTTP API.
/// </summary>
public class ProjectService
{
    private readonly HttpClient _http;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProjectService"/> class.
    /// </summary>
    /// <param name="http">Injected HttpClient for API calls.</param>
    public ProjectService(HttpClient http)
    {
        _http = http;
    }

    /// <summary>
    /// Fetches all projects from the API.
    /// </summary>
    /// <returns>List of Project objects.</returns>
    public async Task<List<Project>> GetProjectsAsync()
    {
        try
        {
            var response = await _http.GetAsync("api/projects");
            if (response.IsSuccessStatusCode)
            {
                var projects = await response.Content.ReadFromJsonAsync<List<Project>>();
                return projects ?? new List<Project>();
            }
            else
            {
                Console.Error.WriteLine($"Failed to fetch projects: {response.StatusCode}");
                return new List<Project>();
            }
        }
        catch (HttpRequestException ex)
        {
            Console.Error.WriteLine($"Request error while fetching projects: {ex.Message}");
            return new List<Project>();
        }
    }

    /// <summary>
    /// Adds a new project via the API.
    /// </summary>
    /// <param name="newProject">The project to add.</param>
    public async Task AddProjectAsync(Project newProject)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/projects", newProject);
            if (!response.IsSuccessStatusCode)
            {
                Console.Error.WriteLine($"Failed to add project: {response.StatusCode}");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.Error.WriteLine($"Request error while adding project: {ex.Message}");
        }
    }

    /// <summary>
    /// Updates an existing project via the API.
    /// </summary>
    /// <param name="project">The project to update.</param>
    public async Task UpdateProjectAsync(Project project)
    {
        await _http.PutAsJsonAsync($"api/projects/{project.Id}", project);
    }

    /// <summary>
    /// Deletes a project by ID via the API.
    /// </summary>
    /// <param name="id">The ID of the project to delete.</param>
    public async Task DeleteProjectAsync(int id)
    {
        await _http.DeleteAsync($"api/projects/{id}");
    }
}
