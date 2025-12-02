import React, { createContext, useState, useContext, useEffect } from 'react';
import { mockUsers } from '../data/mockData';

const AuthContext = createContext();

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within AuthProvider');
  }
  return context;
};

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // Simuler la récupération de l'utilisateur depuis le localStorage
    const storedUser = localStorage.getItem('shadowcat_user');
    if (storedUser) {
      setUser(JSON.parse(storedUser));
    }
    setLoading(false);
  }, []);

  const login = async (username, password) => {
    // Simulation de l'authentification
    setLoading(true);
    
    // Simuler un délai réseau
    await new Promise(resolve => setTimeout(resolve, 1000));
    
    const user = mockUsers.find(u => u.username === username);
    
    if (user) {
      // Simuler la vérification du mot de passe
      const authenticatedUser = {
        ...user,
        isOnline: true,
        lastSeen: new Date().toISOString()
      };
      
      setUser(authenticatedUser);
      localStorage.setItem('shadowcat_user', JSON.stringify(authenticatedUser));
      setLoading(false);
      return { success: true };
    }
    
    setLoading(false);
    return { success: false, error: 'Identifiants invalides' };
  };

  const register = async (userData) => {
    setLoading(true);
    
    // Simuler un délai réseau
    await new Promise(resolve => setTimeout(resolve, 1500));
    
    // Vérifier si l'utilisateur existe déjà
    const existingUser = mockUsers.find(
      u => u.username === userData.username || u.email === userData.email
    );
    
    if (existingUser) {
      setLoading(false);
      return { success: false, error: 'Utilisateur déjà existant' };
    }
    
    // Créer le nouvel utilisateur avec les clés cryptographiques
    const newUser = {
      id: `550e8400-e29b-41d4-a716-${Date.now()}`,
      ...userData,
      passwordHash: "$2b$10$" + Math.random().toString(36),
      createdAt: new Date().toISOString(),
      lastSeen: new Date().toISOString(),
      isOnline: true,
      isPhoneVerified: false,
      isEmailVerified: false,
      isActive: true,
      status: "🔒 Nouveau membre",
      // Génération simulée des clés Signal Protocol
      identityKeyPublic: "MCowBQYDK2VwAyEA" + Math.random().toString(36),
      signedPreKeyPublic: "MCowBQYDK2VuAyEA" + Math.random().toString(36),
      signedPreKeySignature: "SIGNATURE_" + Math.random().toString(36),
      signedPreKeyId: Math.floor(Math.random() * 1000),
      avatar: `https://api.dicebear.com/7.x/avataaars/svg?seed=${userData.username}`
    };
    
    // Ajouter à la liste mock (en production, ce serait une API)
    mockUsers.push(newUser);
    
    setUser(newUser);
    localStorage.setItem('shadowcat_user', JSON.stringify(newUser));
    setLoading(false);
    
    return { success: true };
  };

  const logout = () => {
    setUser(null);
    localStorage.removeItem('shadowcat_user');
  };

  const value = {
    user,
    login,
    register,
    logout,
    loading
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};