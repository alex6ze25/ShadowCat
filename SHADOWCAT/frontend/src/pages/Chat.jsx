import React, { useState, useRef, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { useNavigate } from 'react-router-dom';
import { mockUsers, mockMessages, mockConversations } from '../data/mockData';
import { 
  Send, Paperclip, Smile, Search, MoreVertical, 
  Shield, Lock, CheckCheck, Check, Phone, Video,
  Settings, LogOut, Users, Bell, Key, Info
} from 'lucide-react';
import { format } from 'date-fns';
import { fr } from 'date-fns/locale';

const Chat = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const [selectedConversation, setSelectedConversation] = useState(null);
  const [messageInput, setMessageInput] = useState('');
  const [messages, setMessages] = useState([]);
  const [searchQuery, setSearchQuery] = useState('');
  const [showEncryptionInfo, setShowEncryptionInfo] = useState(false);
  const [isTyping, setIsTyping] = useState(false);
  const messageEndRef = useRef(null);
  const inputRef = useRef(null);

  // Charger les messages au changement de conversation
  useEffect(() => {
    if (selectedConversation) {
      const conversationMessages = mockMessages.filter(msg => 
        (msg.senderId === user.id && msg.receiverId === selectedConversation.otherUser.id) ||
        (msg.senderId === selectedConversation.otherUser.id && msg.receiverId === user.id)
      );
      setMessages(conversationMessages);
    }
  }, [selectedConversation, user]);

  // Auto-scroll vers le bas
  useEffect(() => {
    messageEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  // Obtenir les conversations de l'utilisateur
  const getUserConversations = () => {
    const conversations = [];
    
    mockConversations.forEach(conv => {
      if (conv.participants.includes(user.id)) {
        const otherUserId = conv.participants.find(id => id !== user.id);
        const otherUser = mockUsers.find(u => u.id === otherUserId);
        
        if (otherUser) {
          conversations.push({
            ...conv,
            otherUser
          });
        }
      }
    });

    // Ajouter les autres utilisateurs sans conversation
    mockUsers.forEach(u => {
      if (u.id !== user.id && !conversations.find(c => c.otherUser.id === u.id)) {
        conversations.push({
          id: `conv-new-${u.id}`,
          participants: [user.id, u.id],
          otherUser: u,
          lastMessage: null,
          unreadCount: 0,
          encryptionStatus: 'verified'
        });
      }
    });

    return conversations;
  };

  const conversations = getUserConversations();

  // Filtrer les conversations par recherche
  const filteredConversations = conversations.filter(conv => 
    conv.otherUser.username.toLowerCase().includes(searchQuery.toLowerCase()) ||
    conv.otherUser.firstName?.toLowerCase().includes(searchQuery.toLowerCase()) ||
    conv.otherUser.lastName?.toLowerCase().includes(searchQuery.toLowerCase())
  );

  // Envoyer un message
  const sendMessage = () => {
    if (!messageInput.trim() || !selectedConversation) return;

    const newMessage = {
      id: `msg-${Date.now()}`,
      senderId: user.id,
      receiverId: selectedConversation.otherUser.id,
      content: messageInput,
      encryptedContent: btoa(messageInput), // Simulation du chiffrement
      timestamp: new Date().toISOString(),
      isRead: false,
      isEncrypted: true,
      messageKeys: {
        ephemeralPublic: "MCowBQYDK2VuAyEA" + Math.random().toString(36),
        chainKey: "CHAIN_KEY_" + Math.random().toString(36),
        messageKey: "MESSAGE_KEY_" + Math.random().toString(36)
      }
    };

    setMessages([...messages, newMessage]);
    setMessageInput('');
    
    // Simuler la réponse
    setTimeout(() => {
      simulateReceivedMessage();
    }, 2000);
  };

  // Simuler la réception d'un message
  const simulateReceivedMessage = () => {
    if (!selectedConversation) return;
    
    const responses = [
      "Message bien reçu et déchiffré ! ✅",
      "Parfait, la session est sécurisée 🔐",
      "Excellente idée ! Je suis d'accord 👍",
      "Les clés ont été mises à jour avec succès",
      "Aucune fuite détectée, tout est sécurisé"
    ];
    
    const receivedMessage = {
      id: `msg-${Date.now()}-received`,
      senderId: selectedConversation.otherUser.id,
      receiverId: user.id,
      content: responses[Math.floor(Math.random() * responses.length)],
      encryptedContent: btoa(responses[0]),
      timestamp: new Date().toISOString(),
      isRead: true,
      isEncrypted: true,
      messageKeys: {
        ephemeralPublic: "MCowBQYDK2VuAyEA" + Math.random().toString(36),
        chainKey: "CHAIN_KEY_" + Math.random().toString(36),
        messageKey: "MESSAGE_KEY_" + Math.random().toString(36)
      }
    };
    
    setMessages(prev => [...prev, receivedMessage]);
  };

  // Simuler l'indicateur de frappe
  const handleTyping = () => {
    if (!isTyping) {
      setIsTyping(true);
      setTimeout(() => setIsTyping(false), 1000);
    }
  };

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const formatMessageTime = (timestamp) => {
    const date = new Date(timestamp);
    return format(date, 'HH:mm', { locale: fr });
  };

  const formatLastSeen = (timestamp) => {
    const date = new Date(timestamp);
    const now = new Date();
    const diffHours = Math.abs(now - date) / 36e5;
    
    if (diffHours < 1) return 'En ligne';
    if (diffHours < 24) return `Vu à ${format(date, 'HH:mm', { locale: fr })}`;
    return format(date, 'dd/MM/yyyy', { locale: fr });
  };

  return (
    <div className="h-screen flex bg-gradient-to-br from-shadow-950 via-shadow-900 to-shadow-950">
      {/* Sidebar gauche - Liste des conversations */}
      <div className="w-80 glass-effect border-r border-white/10 flex flex-col">
        {/* Header */}
        <div className="p-4 border-b border-white/10">
          <div className="flex items-center justify-between mb-4">
            <div className="flex items-center space-x-3">
              <div className="relative">
                <img 
                  src={user.avatar || `https://api.dicebear.com/7.x/avataaars/svg?seed=${user.username}`}
                  alt={user.username}
                  className="w-10 h-10 rounded-full border-2 border-cyan-400"
                />
                <div className="absolute bottom-0 right-0 w-3 h-3 bg-green-400 rounded-full border-2 border-shadow-900"></div>
              </div>
              <div>
                <h2 className="font-semibold text-white">{user.firstName || user.username}</h2>
                <p className="text-xs text-gray-400">{user.status}</p>
              </div>
            </div>
            <div className="flex items-center space-x-1">
              <button className="p-2 hover:bg-white/10 rounded-lg transition-colors">
                <Bell className="w-4 h-4 text-gray-400" />
              </button>
              <button className="p-2 hover:bg-white/10 rounded-lg transition-colors">
                <Settings className="w-4 h-4 text-gray-400" />
              </button>
              <button onClick={handleLogout} className="p-2 hover:bg-white/10 rounded-lg transition-colors">
                <LogOut className="w-4 h-4 text-gray-400" />
              </button>
            </div>
          </div>
          
          {/* Barre de recherche */}
          <div className="relative">
            <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 w-4 h-4 text-gray-400" />
            <input
              type="text"
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              placeholder="Rechercher une conversation..."
              className="w-full pl-9 pr-3 py-2 bg-white/5 border border-white/10 rounded-lg focus:outline-none focus:border-cyan-400 text-white placeholder-gray-500 text-sm"
            />
          </div>
        </div>

        {/* Liste des conversations */}
        <div className="flex-1 overflow-y-auto">
          {filteredConversations.map(conversation => (
            <button
              key={conversation.id}
              onClick={() => setSelectedConversation(conversation)}
              className={`w-full p-4 hover:bg-white/5 transition-colors flex items-center space-x-3 ${
                selectedConversation?.id === conversation.id ? 'bg-white/10 border-l-2 border-cyan-400' : ''
              }`}
            >
              <div className="relative flex-shrink-0">
                <img 
                  src={conversation.otherUser.avatar}
                  alt={conversation.otherUser.username}
                  className="w-12 h-12 rounded-full"
                />
                {conversation.otherUser.isOnline && (
                  <div className="absolute bottom-0 right-0 w-3 h-3 bg-green-400 rounded-full border-2 border-shadow-900"></div>
                )}
              </div>
              <div className="flex-1 text-left">
                <div className="flex items-center justify-between">
                  <h3 className="font-semibold text-white text-sm">
                    {conversation.otherUser.firstName} {conversation.otherUser.lastName}
                  </h3>
                  {conversation.lastMessage && (
                    <span className="text-xs text-gray-400">
                      {formatMessageTime(conversation.lastMessage.timestamp)}
                    </span>
                  )}
                </div>
                <div className="flex items-center justify-between mt-1">
                  <p className="text-xs text-gray-400 truncate">
                    {conversation.lastMessage ? conversation.lastMessage.content : 'Démarrer une conversation'}
                  </p>
                  <div className="flex items-center space-x-1">
                    {conversation.encryptionStatus === 'verified' && (
                      <Lock className="w-3 h-3 text-green-400" />
                    )}
                    {conversation.unreadCount > 0 && (
                      <span className="bg-cyan-500 text-white text-xs rounded-full px-1.5 py-0.5 min-w-[20px] text-center">
                        {conversation.unreadCount}
                      </span>
                    )}
                  </div>
                </div>
              </div>
            </button>
          ))}
        </div>
      </div>

      {/* Zone de chat principale */}
      {selectedConversation ? (
        <div className="flex-1 flex flex-col">
          {/* Header de la conversation */}
          <div className="glass-effect border-b border-white/10 px-6 py-4">
            <div className="flex items-center justify-between">
              <div className="flex items-center space-x-4">
                <img 
                  src={selectedConversation.otherUser.avatar}
                  alt={selectedConversation.otherUser.username}
                  className="w-10 h-10 rounded-full"
                />
                <div>
                  <div className="flex items-center space-x-2">
                    <h2 className="font-semibold text-white">
                      {selectedConversation.otherUser.firstName} {selectedConversation.otherUser.lastName}
                    </h2>
                    <Shield className="w-4 h-4 text-green-400" />
                  </div>
                  <p className="text-xs text-gray-400">
                    {selectedConversation.otherUser.isOnline ? (
                      <span className="flex items-center">
                        <span className="w-2 h-2 bg-green-400 rounded-full mr-1"></span>
                        En ligne
                      </span>
                    ) : (
                      formatLastSeen(selectedConversation.otherUser.lastSeen)
                    )}
                  </p>
                </div>
              </div>
              <div className="flex items-center space-x-2">
                <button 
                  onClick={() => setShowEncryptionInfo(!showEncryptionInfo)}
                  className="p-2 hover:bg-white/10 rounded-lg transition-colors"
                >
                  <Key className="w-5 h-5 text-gray-400" />
                </button>
                <button className="p-2 hover:bg-white/10 rounded-lg transition-colors">
                  <Phone className="w-5 h-5 text-gray-400" />
                </button>
                <button className="p-2 hover:bg-white/10 rounded-lg transition-colors">
                  <Video className="w-5 h-5 text-gray-400" />
                </button>
                <button className="p-2 hover:bg-white/10 rounded-lg transition-colors">
                  <MoreVertical className="w-5 h-5 text-gray-400" />
                </button>
              </div>
            </div>
            
            {/* Info de chiffrement */}
            {showEncryptionInfo && (
              <div className="mt-4 p-3 bg-green-500/10 border border-green-500/30 rounded-lg animate-slide-up">
                <div className="flex items-start space-x-2">
                  <Shield className="w-4 h-4 text-green-400 mt-0.5" />
                  <div className="text-xs text-gray-300">
                    <p className="font-semibold text-green-400 mb-1">Conversation chiffrée de bout en bout</p>
                    <p>Les messages sont sécurisés avec le protocole Signal. Personne, pas même ShadowCat, ne peut lire vos messages.</p>
                    <div className="mt-2 font-mono text-[10px] text-gray-400">
                      <p>Empreinte de sécurité:</p>
                      <p className="break-all">{selectedConversation.otherUser.identityKeyPublic.substring(0, 50)}...</p>
                    </div>
                  </div>
                </div>
              </div>
            )}
          </div>

          {/* Zone des messages */}
          <div className="flex-1 overflow-y-auto p-6 space-y-4">
            {messages.length === 0 ? (
              <div className="flex flex-col items-center justify-center h-full text-center">
                <div className="w-20 h-20 rounded-full glass-effect flex items-center justify-center mb-4">
                  <Lock className="w-10 h-10 text-cyan-400" />
                </div>
                <h3 className="text-xl font-semibold text-white mb-2">Conversation sécurisée</h3>
                <p className="text-gray-400 text-sm max-w-md">
                  Les messages envoyés dans cette conversation sont protégés par un chiffrement de bout en bout. 
                  Démarrez la conversation en toute sécurité.
                </p>
              </div>
            ) : (
              <>
                {messages.map(message => (
                  <div
                    key={message.id}
                    className={`flex ${message.senderId === user.id ? 'justify-end' : 'justify-start'} animate-slide-up`}
                  >
                    <div className={`max-w-[70%] ${message.senderId === user.id ? 'order-2' : 'order-1'}`}>
                      <div className={`rounded-2xl px-4 py-2 ${
                        message.senderId === user.id 
                          ? 'bg-gradient-to-r from-cyan-500 to-purple-500 text-white' 
                          : 'glass-effect text-white'
                      }`}>
                        <p className="text-sm">{message.content}</p>
                        <div className="flex items-center justify-end space-x-1 mt-1">
                          <span className="text-xs opacity-70">
                            {formatMessageTime(message.timestamp)}
                          </span>
                          {message.senderId === user.id && (
                            <>
                              {message.isEncrypted && <Lock className="w-3 h-3 opacity-70" />}
                              {message.isRead ? (
                                <CheckCheck className="w-3 h-3 text-cyan-300" />
                              ) : (
                                <Check className="w-3 h-3 opacity-70" />
                              )}
                            </>
                          )}
                        </div>
                      </div>
                    </div>
                  </div>
                ))}
                
                {/* Indicateur de frappe */}
                {isTyping && (
                  <div className="flex justify-start animate-slide-up">
                    <div className="glass-effect rounded-2xl px-4 py-2">
                      <div className="flex space-x-1">
                        <div className="w-2 h-2 bg-gray-400 rounded-full animate-bounce" style={{ animationDelay: '0ms' }}></div>
                        <div className="w-2 h-2 bg-gray-400 rounded-full animate-bounce" style={{ animationDelay: '150ms' }}></div>
                        <div className="w-2 h-2 bg-gray-400 rounded-full animate-bounce" style={{ animationDelay: '300ms' }}></div>
                      </div>
                    </div>
                  </div>
                )}
                
                <div ref={messageEndRef} />
              </>
            )}
          </div>

          {/* Zone de saisie */}
          <div className="glass-effect border-t border-white/10 p-4">
            <div className="flex items-end space-x-2">
              <button className="p-2 hover:bg-white/10 rounded-lg transition-colors">
                <Paperclip className="w-5 h-5 text-gray-400" />
              </button>
              <div className="flex-1 relative">
                <input
                  ref={inputRef}
                  type="text"
                  value={messageInput}
                  onChange={(e) => {
                    setMessageInput(e.target.value);
                    handleTyping();
                  }}
                  onKeyPress={(e) => e.key === 'Enter' && sendMessage()}
                  placeholder="Écrire un message chiffré..."
                  className="w-full px-4 py-3 bg-white/5 border border-white/10 rounded-lg focus:outline-none focus:border-cyan-400 text-white placeholder-gray-500"
                />
                <button className="absolute right-2 top-1/2 transform -translate-y-1/2 p-1 hover:bg-white/10 rounded transition-colors">
                  <Smile className="w-5 h-5 text-gray-400" />
                </button>
              </div>
              <button 
                onClick={sendMessage}
                disabled={!messageInput.trim()}
                className={`p-3 rounded-lg transition-all ${
                  messageInput.trim() 
                    ? 'bg-gradient-to-r from-cyan-500 to-purple-500 hover:shadow-lg hover:shadow-cyan-500/25 text-white' 
                    : 'bg-white/5 text-gray-500 cursor-not-allowed'
                }`}
              >
                <Send className="w-5 h-5" />
              </button>
            </div>
            <p className="text-xs text-gray-500 mt-2 flex items-center justify-center">
              <Lock className="w-3 h-3 mr-1" />
              Les messages sont chiffrés de bout en bout
            </p>
          </div>
        </div>
      ) : (
        // État vide - Aucune conversation sélectionnée
        <div className="flex-1 flex items-center justify-center">
          <div className="text-center">
            <div className="inline-flex items-center justify-center w-24 h-24 rounded-full glass-effect neon-glow mb-4">
              <Users className="w-12 h-12 text-cyan-400" />
            </div>
            <h2 className="text-2xl font-semibold text-white mb-2">Bienvenue sur ShadowCat</h2>
            <p className="text-gray-400 max-w-md">
              Sélectionnez une conversation pour commencer à envoyer des messages chiffrés
            </p>
            <div className="mt-6 flex items-center justify-center space-x-4 text-sm text-gray-500">
              <span className="flex items-center">
                <Shield className="w-4 h-4 mr-1 text-green-400" />
                Chiffrement E2E
              </span>
              <span>•</span>
              <span className="flex items-center">
                <Lock className="w-4 h-4 mr-1 text-cyan-400" />
                Signal Protocol
              </span>
              <span>•</span>
              <span className="flex items-center">
                <Key className="w-4 h-4 mr-1 text-purple-400" />
                Zero-Knowledge
              </span>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default Chat;