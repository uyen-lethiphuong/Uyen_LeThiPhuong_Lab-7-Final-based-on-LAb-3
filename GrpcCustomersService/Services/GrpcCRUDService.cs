
using Grpc.Core;
using GrpcCustomersService;
using DataAccess = Uyen_LeThiPhuong_Lab2.Data;
using ModelAccess = Uyen_LeThiPhuong_Lab2.Models;

public class GrpcCRUDService : CustomerService.CustomerServiceBase
{

    private DataAccess.LibraryContext db = null;

    public GrpcCRUDService(DataAccess.LibraryContext db)
    {
        this.db = db;
    }

    public override Task<CustomerList> GetAll(Empty empty, ServerCallContext
context)
    {

        CustomerList pl = new CustomerList();
        var query = from cust in db.Customer
                    select new Customer()
                    {
                        CustomerId = cust.CustomerId,
                        Name = cust.Name,
                        Adress = cust.Adress,
                        Birthdate = cust.BirthDate.ToString("yyyy-MM-dd")
                    };
        pl.Item.AddRange(query.ToArray());
        return Task.FromResult(pl);

    }

    public override Task<Empty> Insert(Customer requestData, ServerCallContext
context)
    {
        db.Customer.Add(new ModelAccess.Customer
        {
            //CustomerId = requestData.CustomerId,
            Name = requestData.Name,
            Adress = requestData.Adress,
            BirthDate = DateTime.Parse(requestData.Birthdate)
        });
        db.SaveChanges();
        return Task.FromResult(new Empty());
    }
    public override Task<Customer> Get(CustomerId requestData, ServerCallContext context)
    {
        var data = db.Customer.Find(requestData.Id);

        Customer emp = new Customer()
        {
            CustomerId = data.CustomerId,
            Name = data.Name,
            Adress = data.Adress

        };
        return Task.FromResult(emp);
    }
    // 4. Hàm Delete (Theo Trang 10)
    public override Task<Empty> Delete(CustomerId requestData, ServerCallContext context)
    {
        var data = db.Customer.Find(requestData.Id);

        if (data != null)
        {
            db.Customer.Remove(data);
            db.SaveChanges();
        }

        return Task.FromResult(new Empty());
    }
    public override Task<Customer> Update(Customer requestData, ServerCallContext context)
    {
        // Tìm đối tượng trong DB
        var item = db.Customer.Find(requestData.CustomerId);

        if (item == null)
        {
            // Xử lý khi không tìm thấy, ở đây ta cứ return requestData hoặc throw RpcException
            throw new RpcException(new Status(StatusCode.NotFound, $"Customer with ID={requestData.CustomerId} is not found."));
        }

        // Cập nhật thông tin
        item.Name = requestData.Name;
        item.Adress = requestData.Adress;
        item.BirthDate = DateTime.Parse(requestData.Birthdate);

        // Lưu DB
        db.SaveChanges();

        return Task.FromResult(requestData);
    }
    // Thêm vào GrpcCRUDService.cs
   
    }
