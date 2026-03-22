TRUNCATE TABLE Finance;
INSERT INTO Finance (Profit, ProjectedProfit, Expenses, [NetProfit(%)], [Date])
SELECT 
    -- Profit
    SUM(s.Price) 
      - SUM(p.StockPrice / (p.Quantity_Packs * p.UnitsinPack)) AS Profit,

    -- Projected Profit
    (SUM(s.Price) + ISNULL(SUM(se.ExpCost),0)) 
      - SUM(p.StockPrice / (p.Quantity_Packs * p.UnitsinPack)) AS ProjectedProfit,

    -- Expenses
    ISNULL(SUM(se.ExpCost),0) AS Expenses,
    
    -- Net Profit Percentage
    (
      (SUM(s.Price) 
        - SUM(p.StockPrice / (p.Quantity_Packs * p.UnitsinPack)))
      / NULLIF(SUM(p.StockPrice),0)
    ) * 100 AS NetProfitPercentage,

    -- Date (weekly interval)
   DATEADD(WEEK, DATEDIFF(WEEK, 0, s.Datesold), 0) AS [Date]
FROM Sales s
JOIN Purchases p ON s.Name = p.Name
LEFT JOIN SalesExpenses se ON s.Name = se.Product
WHERE DATEPART(YEAR, s.Datesold) = DATEPART(YEAR, GETDATE())
  AND DATEPART(YEAR, s.Datesold) = DATEPART(YEAR, GETDATE())
GROUP BY DATEADD(WEEK, DATEDIFF(WEEK, 0, s.Datesold), 0)





SELECT * FROM Finance;