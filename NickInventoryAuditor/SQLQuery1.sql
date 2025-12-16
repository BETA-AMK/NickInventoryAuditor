
-- input scode and store_code
SELECT s_code, bookcode, barcode, bookname, sprice, location, ts.quantity FROM [dbo].[tblbookinf] AS tbi
JOIN [dbo].[tblstore] AS ts ON tbi.s_code = ts.s_code_book
WHERE barcode = '3574661234090' AND ts.s_code_store = 1
-- 4035219022105 - 4010355252845 - 3574661234090 - 4002554144786
SELECT TOP 100 s_code, bookcode, barcode, bookname, sprice, location, ts.quantity FROM [dbo].[tblbookinf] AS tbi
JOIN [dbo].[tblstore] AS ts ON tbi.s_code = ts.s_code_book

SELECT * FROM [dbo].[tblanbar] WHERE s_code_book = 100042

SELECT TOP 100 * FROM [dbo].[tblbookinf] 

SELECT TOP 100 * FROM [dbo].[tblstore] WHERE s_code_book = 100042


INSERT INTO [dbo].[tblanbar] (s_code_book, bookcode, bookname, s_code_store, quantity, level_)
VALUES (100042, 100042, 'test test', 1, 30, 2)

SELECT TOP 100 * FROM [dbo].[tblbookinf]

SELECT s_code FROM [dbo].[tblstoreinf]

UPDATE [dbo].[tblbookinf] SET location = 'a6' WHERE barcode = '3574661234090'