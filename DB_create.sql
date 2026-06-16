create database DBDemo
go

use DBDemo
go


create table [Order] (
OrderId int primary key identity,
CustomerName varchar(20),
OrderDate date, 
Status varchar(20)  -- (pendind , aproved, cancelled)
)
go

create table [OrderDetails] (
OrderDetailId int primary key identity,
OrderId int references [Order](OrderId),
ProductName varchar (100),
Quantity int
) 
go

create type CreateOrderDetailType as table
(
ProductName varchar(100),
Quantity int
)
go

create proc sp_createOrder (
@CustomerName varchar(20),
@OrderDate date,
@Details CreateOrderDetailType READONLY,
@OrderId int output
)
as
begin 
	begin try
		begin transaction 
				insert into [Order] (CustomerName,OrderDate,Status)
				Values ( @CustomerName,@OrderDate,'Pending')
	
				set @OrderId = SCOPE_IDENTITY()

				insert into OrderDetails (OrderId,ProductName,Quantity)
				select  @OrderId , ProductName , Quantity
				from @Details
		commit transaction
	end try
	begin catch
		ROLLBACK TRANSACTION 
		set @OrderId = 0
	end catch
end


create type EditOrderDetailType as table
( 
OrderDetailId int,
Quantity int
)
go

create proc sp_editOrder (
@OrderId int,
@Status varchar(20),
@Details EditOrderDetailType READONLY,
@HasError int output
)
as
begin 
	begin try
		begin transaction 
			update  [Order]  set Status = @Status
			where OrderId = @OrderId
			
			update od set od.Quantity =  odp.Quantity
			from OrderDetails od 
			inner join @Details odp
			on od.OrderId = @OrderId
			and od.OrderDetailId = odp.OrderDetailId
			
			set @HasError = 0
		commit transaction
	end try
	begin catch
		ROLLBACK TRANSACTION 
		set @HasError = 1
	end catch
end

--select *  from [Order] for xml path('order'),root ('orders'), type 

create proc sp_getOrders
as 
begin
	select o.OrderId, o.CustomerName , o.OrderDate , o.Status ,
	(
	select od.OrderDetailId,od.ProductName, od.Quantity 
	from  OrderDetails od where o.OrderId = od.OrderId
	for xml path('Detail'), type
	) as Details
	from [Order] o 
	for xml path('Order'),root ('Orders'), type 
end

-- exec sp_getOrders

create proc sp_deleteOrder
(
@OrderId int,
@Deleted int output
)
as 
begin
 DELETE from OrderDetails where OrderId = @OrderId
 delete from [Order] where OrderId = @OrderId
 set @Deleted = iif(@@ROWCOUNT > 0,1,0)
end

/*
select * from [Order]
select * from OrderDetails
*/