import React, { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { Lock, Mail, Eye, EyeOff, Shield, Fingerprint, Key } from 'lucide-react';

const Login = () => {
  const [formData, setFormData] = useState({
    username: '',
    password: ''
  });
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);
    
    const result = await login(formData.username, formData.password);
    
    if (result.success) {
      navigate('/chat');
    } else {
      setError(result.error);
      // Animation d'erreur
      const form = document.getElementById('login-form');
      form.classList.add('animate-pulse');
      setTimeout(() => form.classList.remove('animate-pulse'), 500);
    }
    
    setIsLoading(false);
  };

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  // Remplissage rapide pour les tests
  const fillTestCredentials = () => {
    setFormData({
      username: 'alice_secure',
      password: 'test123'
    });
  };

  return (
    <div className="min-h-screen flex items-center justify-center p-4">
      <div className="absolute inset-0 overflow-hidden">
        {/* Animation de fond */}
        <div className="absolute -top-40 -right-40 w-80 h-80 bg-cyan-500 rounded-full opacity-10 animate-pulse-soft"></div>
        <div className="absolute -bottom-40 -left-40 w-80 h-80 bg-purple-500 rounded-full opacity-10 animate-pulse-soft"></div>
      </div>
      
      <div className="w-full max-w-md relative">
        {/* Header avec animation */}
        <div className="text-center mb-8 animate-slide-up">
          <div className="inline-flex items-center justify-center w-20 h-20 rounded-full glass-effect neon-glow mb-4">
            <Shield className="w-10 h-10 text-cyan-400" />
          </div>
          <h1 className="text-4xl font-bold bg-gradient-to-r from-cyan-400 to-purple-400 bg-clip-text text-transparent">
            ShadowCat
          </h1>
          <p className="text-gray-400 mt-2">Messagerie chiffrée de bout en bout</p>
        </div>

        {/* Formulaire */}
        <form 
          id="login-form"
          onSubmit={handleSubmit} 
          className="glass-effect rounded-2xl p-8 space-y-6 animate-fade-in"
        >
          {/* Indicateur de sécurité */}
          <div className="flex items-center justify-center space-x-2 text-xs text-cyan-400">
            <Fingerprint className="w-4 h-4" />
            <span>Connexion sécurisée avec Signal Protocol</span>
          </div>

          {error && (
            <div className="bg-red-500/10 border border-red-500/50 rounded-lg p-3 text-red-400 text-sm animate-slide-in">
              {error}
            </div>
          )}

          <div className="space-y-4">
            {/* Champ username */}
            <div>
              <label className="block text-sm font-medium text-gray-300 mb-2">
                Nom d'utilisateur
              </label>
              <div className="relative">
                <Mail className="absolute left-3 top-1/2 transform -translate-y-1/2 w-5 h-5 text-gray-400" />
                <input
                  type="text"
                  name="username"
                  value={formData.username}
                  onChange={handleChange}
                  className="w-full pl-10 pr-3 py-3 bg-white/5 border border-white/10 rounded-lg focus:outline-none focus:border-cyan-400 focus:ring-1 focus:ring-cyan-400 transition-all text-white placeholder-gray-500"
                  placeholder="alice_secure"
                  required
                />
              </div>
            </div>

            {/* Champ mot de passe */}
            <div>
              <label className="block text-sm font-medium text-gray-300 mb-2">
                Mot de passe
              </label>
              <div className="relative">
                <Lock className="absolute left-3 top-1/2 transform -translate-y-1/2 w-5 h-5 text-gray-400" />
                <input
                  type={showPassword ? 'text' : 'password'}
                  name="password"
                  value={formData.password}
                  onChange={handleChange}
                  className="w-full pl-10 pr-10 py-3 bg-white/5 border border-white/10 rounded-lg focus:outline-none focus:border-cyan-400 focus:ring-1 focus:ring-cyan-400 transition-all text-white placeholder-gray-500"
                  placeholder="••••••••"
                  required
                />
                <button
                  type="button"
                  onClick={() => setShowPassword(!showPassword)}
                  className="absolute right-3 top-1/2 transform -translate-y-1/2 text-gray-400 hover:text-white transition-colors"
                >
                  {showPassword ? <EyeOff className="w-5 h-5" /> : <Eye className="w-5 h-5" />}
                </button>
              </div>
            </div>
          </div>

          {/* Options supplémentaires */}
          <div className="flex items-center justify-between text-sm">
            <label className="flex items-center space-x-2 text-gray-300">
              <input type="checkbox" className="rounded border-gray-600" />
              <span>Se souvenir de moi</span>
            </label>
            <a href="#" className="text-cyan-400 hover:text-cyan-300 transition-colors">
              Mot de passe oublié ?
            </a>
          </div>

          {/* Bouton de connexion */}
          <button
            type="submit"
            disabled={isLoading}
            className="w-full py-3 bg-gradient-to-r from-cyan-500 to-purple-500 text-white font-semibold rounded-lg hover:shadow-lg hover:shadow-cyan-500/25 transform hover:scale-[1.02] transition-all disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {isLoading ? (
              <span className="flex items-center justify-center">
                <svg className="animate-spin h-5 w-5 mr-2" viewBox="0 0 24 24">
                  <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" fill="none" />
                  <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
                </svg>
                Connexion sécurisée...
              </span>
            ) : (
              <span className="flex items-center justify-center">
                <Key className="w-5 h-5 mr-2" />
                Se connecter
              </span>
            )}
          </button>

          {/* Bouton de test */}
          <button
            type="button"
            onClick={fillTestCredentials}
            className="w-full py-2 text-gray-400 text-sm hover:text-white transition-colors"
          >
            Utiliser les identifiants de test
          </button>

          {/* Lien inscription */}
          <div className="text-center pt-4 border-t border-white/10">
            <p className="text-gray-400">
              Pas encore de compte ?{' '}
              <Link to="/register" className="text-cyan-400 hover:text-cyan-300 font-semibold transition-colors">
                Créer un compte sécurisé
              </Link>
            </p>
          </div>
        </form>

        {/* Indicateur de sécurité */}
        <div className="mt-6 flex items-center justify-center space-x-4 text-xs text-gray-500">
          <span>🔒 TLS 1.3</span>
          <span>•</span>
          <span>🛡️ E2EE</span>
          <span>•</span>
          <span>🔐 Zero-Knowledge</span>
        </div>
      </div>
    </div>
  );
};

export default Login;