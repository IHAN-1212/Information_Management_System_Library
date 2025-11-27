use Library_GM_System
create table Users
(
UserID char(18) primary key,
UserName varchar(50),
UserTEL char(11),
UserAddress varchar(200),
UserPassword char(26),
UserFine money,
UserType varchar(10)
)
create table Administrators
(
GMID char(18) primary key,
GMPassword char(26),
GMType varchar(10)
)
create table Books
(
BID char(18),
BName varchar(100),
BAuthor varchar(50),
BPrice money,
PubID char(18),
BNumber int,
BType varchar(10),
primary key(BID,PubID)
)
create table Publishers
(
PubID char(18) primary key,
PubName varchar(100)
)
create table Borrowing
(
UserID char(18),
BID char(18),
BDateTime datetime,
BReturnStatus varchar(10),
BReturnTime datetime,
primary key(UserID,BID)
)
