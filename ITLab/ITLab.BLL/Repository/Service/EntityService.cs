using ITLab.BLL.Repository.Entity;

namespace ITLab.BLL.Repository.Service
{
    public class EntityService
    {
        public EntityService()
        {
            _adminService = new AdminRepository();
            _customerService = new CustomerRepository();
            _customerEmpService = new CustomerEmpRepository();
            _customerTechnicianService = new CustomerTechnicianRepository();
            _logTableService = new LogTableRepository();
            _logTypeService = new LogTypeRepository();
            _offerDetailService = new OfferDetailRepository();
            _offerStatusService = new OfferStatusRepository();
            _priceOfferService = new PriceOfferRepository();
            _productService = new ProductRepository();
            _productCategoryService = new ProductCategoryRepository();
            _technicianService = new TechnicianRepository();
            _technician_TalentService = new Technician_TalentRepository();
            _techTalentService = new TechTalentRepository();
            _techTitleService = new TechTitleRepository();
            _ticketService = new TicketRepository();
            _ticketCategoryService = new TicketCategoryRepository();
            _ticketStatusService = new TicketStatusRepository();
        }

        // prop tab kısa kullanım , propfull tab, bunun kullanım sebebi ram optimizasyonu, constractor çalışınca hepsi birden rame çıkmaması için, bu şekilde tanımlanınca çağrılan rame çıkıyor
        private AdminRepository _adminService;
        public AdminRepository AdminService
        {
            get { return _adminService; }
            set { _adminService = value; }
        }

        private CustomerRepository _customerService;
        public CustomerRepository CustomerService
        {
            get { return _customerService; }
            set { _customerService = value; }
        }

        private CustomerEmpRepository _customerEmpService;
        public CustomerEmpRepository CustomerEmpService
        {
            get { return _customerEmpService; }
            set { _customerEmpService = value; }
        }

        private CustomerTechnicianRepository _customerTechnicianService;
        public CustomerTechnicianRepository CustomerTechnicianService
        {
            get { return _customerTechnicianService; }
            set { _customerTechnicianService = value; }
        }

        private LogTableRepository _logTableService;
        public LogTableRepository LogTableService
        {
            get { return _logTableService; }
            set { _logTableService = value; }
        }

        private LogTypeRepository _logTypeService;
        public LogTypeRepository LogTypeService
        {
            get { return _logTypeService; }
            set { _logTypeService = value; }
        }

        private OfferDetailRepository _offerDetailService;
        public OfferDetailRepository OfferDetailService
        {
            get { return _offerDetailService; }
            set { _offerDetailService = value; }
        }

        private OfferStatusRepository _offerStatusService;
        public OfferStatusRepository OfferStatusService
        {
            get { return _offerStatusService; }
            set { _offerStatusService = value; }
        }

        private PriceOfferRepository _priceOfferService;
        public PriceOfferRepository PriceOfferService
        {
            get { return _priceOfferService; }
            set { _priceOfferService = value; }
        }

        private ProductRepository _productService;
        public ProductRepository ProductService
        {
            get { return _productService; }
            set { _productService = value; }
        }

        private ProductCategoryRepository _productCategoryService;
        public ProductCategoryRepository ProductCategoryService
        {
            get { return _productCategoryService; }
            set { _productCategoryService = value; }
        }

        private TechnicianRepository _technicianService;
        public TechnicianRepository TechnicianService
        {
            get { return _technicianService; }
            set { _technicianService = value; }
        }

        private Technician_TalentRepository _technician_TalentService;
        public Technician_TalentRepository Technician_TalentService
        {
            get { return _technician_TalentService; }
            set { _technician_TalentService = value; }
        }

        private TechTalentRepository _techTalentService;
        public TechTalentRepository TechTalentService
        {
            get { return _techTalentService; }
            set { _techTalentService = value; }
        }

        private TechTitleRepository _techTitleService;
        public TechTitleRepository TechTitleService
        {
            get { return _techTitleService; }
            set { _techTitleService = value; }
        }

        private TicketRepository _ticketService;
        public TicketRepository TicketService
        {
            get { return _ticketService; }
            set { _ticketService = value; }
        }

        private TicketCategoryRepository _ticketCategoryService;
        public TicketCategoryRepository TicketCategoryService
        {
            get { return _ticketCategoryService; }
            set { _ticketCategoryService = value; }
        }

        private TicketStatusRepository _ticketStatusService;
        public TicketStatusRepository TicketStatusService
        {
            get { return _ticketStatusService; }
            set { _ticketStatusService = value; }
        }

        // ctrl + m + o => kapama
        // ctrl + m + l => açma
    }
}
