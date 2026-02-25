import React from 'react';
import { useNavigate } from 'react-router-dom';
import { LoginForm } from '../components/LoginForm';
import { useAuthStore } from '../store';

export const LoginPage: React.FC = () => {
  const navigate = useNavigate();
  const { setUser, setToken } = useAuthStore();
  const [loading, setLoading] = React.useState(false);
  const [error, setError] = React.useState('');

  const handleLogin = async (email: string, _password: string) => {
    setLoading(true);
    setError('');
    try {
      // TODO: Call actual login API with email and password
      // const response = await loginService.login(email, password);
      // setToken(response.token);
      // setUser(response.user);
      
      // Mock login for now
      setToken('mock-token');
      setUser({
        id: 1,
        email,
        name: 'User',
        role: 'Solicitante',
        createdAt: new Date().toISOString(),
      });
      navigate('/tickets');
    } catch (err) {
      setError('Falha ao fazer login. Verifique suas credenciais.');
      console.error('Login error:', err);
    } finally {
      setLoading(false);
    }
  };

  return <LoginForm loading={loading} error={error} onSubmit={handleLogin} />;
};
