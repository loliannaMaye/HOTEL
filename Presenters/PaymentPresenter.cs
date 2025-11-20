using HotelRS.Models;
using HotelRS.Repository;
using HotelRS.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelRS.Presenters
{
    public class PaymentPresenter
    {
        private readonly IPaymentsView _view;
        private readonly IPaymentRepository _repo;
        private readonly IReservationInterface _reservationRepository;

        public PaymentPresenter(IPaymentsView view, IPaymentRepository repo, IReservationInterface reservationRepository)
        {
            _reservationRepository = reservationRepository;
            _view = view;
            _repo = repo;
        }
        public IEnumerable<MReservation> GetReservations()
        {
            var repo = new ReservationRepository();
            return repo.GetAll(); 
        }

        public void LoadPayment()
        {
            var payments = _repo.GetAll();
            _view.DisplayPayments(payments);
        }   
        public MPayment GetPaymentById(int id)
        {
            return _repo.GetAll().FirstOrDefault(r => r.PaymentID== id);
        }
        public void DeletePayment(int paymentID)
        {
            try
            {
                _repo.Delete(paymentID);
                LoadPayment();  
                _view.ShowMessage("Reservation deleted successfully!", "Success");
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Error deleting reservation: {ex.Message}", "Error");
            }
        }
       
        public void SavePayment(MPayment payment)
        {
            try
            {
                if (payment.ReservationID == 0)
                    _repo.Add(payment);
                else
                    _repo.Update(payment);
                LoadPayment();
                _view.ShowMessage("Reservation saved successfully!", "Success");
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Error saving reservation: {ex.Message}", "Error");
            }
        }

        public void DeleteGuest(int guestID)
        {
            _repo.Delete(guestID);
            LoadPayment();
            _view.ShowMessage("Guest deleted successfully!", "Success");
        }
        public IEnumerable<MPayment> GetAll()
        {
            return _repo.GetAll();
        }
        public MReservation GetReservationById(int reservationID)
        {
            return _reservationRepository.GetAll().FirstOrDefault(r => r.ReservationID == reservationID);
        }
    }
}