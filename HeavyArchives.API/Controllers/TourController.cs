using Exceptions;
using FluentValidation;
using HeavyArchives.Application.DTOs.Tour;
using HeavyArchives.Application.Interfaces;
using HeavyArchives.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace HeavyArchives.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class TourController : ControllerBase
    {
        private readonly ITourService tourService;
        private readonly ILogger<TourController> logger;
        public TourController(ITourService tourService, ILogger<TourController> logger)
        {
            this.tourService = tourService;
            this.logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTours()
        {
            var tours = await tourService.GetAllToursAsync();
            return Ok(tours);
        }
        [HttpGet("{manager}")]
        public async Task<IActionResult> GetToursByManager(string manager)
        {
            if (manager is null) throw new InvalidInputException("Manager cannot be null");

            var tours = await tourService.GetAllToursByManagerAsync(manager);
            return Ok(tours);
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetTourByName([FromRoute] string name)
        {
            if (name is null) throw new InvalidInputException("Name cannot be null");

            var tour = await tourService.GetTourByNameAsync(name);
            return Ok(tour);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteTour(int id)
        {
            await tourService.DeleteAsync(id);
            return NoContent();
        }
        [HttpPost]
        public async Task<IActionResult> CreateTour(ManipulateTourDTO createDTO)
        {
            var tour = await tourService.CreateTourAsync(createDTO);
            logger.LogInformation("[{Controller}] Tour created: {@Tour}", nameof(TourController), tour);
            return Ok(tour);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateTour(int id, ManipulateTourDTO updateDTO)
        {
            var tour = await tourService.UpdateTourAsync(id, updateDTO);
            return Ok(tour);
        }

        [HttpPatch("{tourId}/concerts/add")]
        public async Task<IActionResult> AddConcertToTour(int tourId, int concertId)
        {
            var tour = await tourService.AddConcertAsync(tourId, concertId);
            return Ok(tour);
        }

        [HttpPatch("{tourId}/concerts/remove")]
        public async Task<IActionResult> RemoveConcertFromTour(int tourId, int concertId)
        {
            var tour = await tourService.RemoveConcertAsync(tourId, concertId);
            return Ok(tour);
        }

        [HttpPatch("{tourId}/supportBand/add")]
        public async Task<IActionResult> AddSupportBandToTour(int tourId, int bandId)
        {
            var tour = await tourService.AddSupportBandAsync(tourId, bandId);
            return Ok(tour);
        }

        [HttpPatch("{tourId}/supportBand/remove")]
        public async Task<IActionResult> RemoveSupportBandToTour(int tourId, int bandId)
        {
            var tour = await tourService.RemoveSupportBandAsync(tourId, bandId);
            return Ok(tour);
        }


    }
}
