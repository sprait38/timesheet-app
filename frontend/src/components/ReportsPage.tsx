import React, { useEffect, useState } from 'react';
import { useReportsStore } from '../store/reportsStore';

const ReportsPage: React.FC = () => {
  const { report, loading, error, fetchReport } = useReportsStore();
  const [year, setYear] = useState(new Date().getFullYear());
  const [month, setMonth] = useState(new Date().getMonth() + 1);

  useEffect(() => {
    fetchReport(year, month);
  }, [year, month]);

  const total = report.reduce((acc, row) => ({ hours: acc.hours + row.hours, amount: acc.amount + row.amount }), { hours: 0, amount: 0 });

  return (
    <div style={{ padding: '20px' }}>
      <h2>Отчёт по проектам</h2>
      <div style={{ marginBottom: '20px' }}>
        <select value={year} onChange={(e) => setYear(Number(e.target.value))}>
          {[2025, 2026, 2027].map(y => <option key={y} value={y}>{y}</option>)}
        </select>
        <select value={month} onChange={(e) => setMonth(Number(e.target.value))}>
          {Array.from({ length: 12 }, (_, i) => i + 1).map(m => <option key={m} value={m}>{m}</option>)}
        </select>
      </div>

      {error && <div style={{ color: 'red' }}>{error}</div>}
      {loading && <div>Загрузка...</div>}

      <table style={{ width: '100%', borderCollapse: 'collapse' }}>
        <thead>
          <tr>
            <th>Проект</th><th>Часы</th><th>Стоимость</th><th>Бюджет</th><th>Освоено</th><th>Статус</th>
          </tr>
        </thead>
        <tbody>
          {report.map(row => (
            <tr key={row.projectId}>
              <td>{row.projectName}</td>
              <td>{row.hours}</td>
              <td>{row.amount.toFixed(2)}</td>
              <td>{row.budget.toFixed(2)}</td>
              <td>{row.percent.toFixed(1)}%</td>
              <td style={{ color: row.overspent ? 'red' : row.risk ? 'orange' : 'green' }}>
                {row.overspent ? 'Перерасход' : row.risk ? 'Риск' : 'ОК'}
              </td>
            </tr>
          ))}
          {report.length > 0 && (
            <tr style={{ fontWeight: 'bold' }}>
              <td>Итого</td>
              <td>{total.hours}</td>
              <td>{total.amount.toFixed(2)}</td>
              <td></td><td></td><td></td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
};

export default ReportsPage;