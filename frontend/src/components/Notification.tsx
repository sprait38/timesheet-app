import React, { useEffect } from 'react';

interface Props {
  message: string;
  type?: 'error' | 'success' | 'info';
  onClose?: () => void;
}

const Notification: React.FC<Props> = ({ message, type = 'error', onClose }) => {
  useEffect(() => {
    if (onClose) {
      const timer = setTimeout(onClose, 5000);
      return () => clearTimeout(timer);
    }
  }, [onClose]);

  const colors = {
    error: '#f44336',
    success: '#4caf50',
    info: '#2196f3',
  };

  return (
    <div style={{
      padding: '10px 16px',
      margin: '10px 0',
      backgroundColor: colors[type],
      color: 'white',
      borderRadius: '4px',
    }}>
      {message}
    </div>
  );
};

export default Notification;