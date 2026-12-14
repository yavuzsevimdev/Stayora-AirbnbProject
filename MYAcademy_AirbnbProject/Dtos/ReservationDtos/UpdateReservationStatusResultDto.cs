namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class UpdateReservationStatusResultDto
    {
        public bool ReviewInvitationTriggered { get; set; }

        public bool ReviewInvitationEmailSent { get; set; }

        public bool ReservationConfirmationEmailTriggered { get; set; }

        public bool ReservationConfirmationEmailSent { get; set; }
    }
}