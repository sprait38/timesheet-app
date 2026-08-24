import React from 'react';
import TimeEntriesPage from './components/TimeEntriesPage';
import ReportsPage from './components/ReportsPage';

const App: React.FC = () => {
  return (
    <div>
      <TimeEntriesPage />
      <hr />
      <ReportsPage />
    </div>
  );
};

export default App;