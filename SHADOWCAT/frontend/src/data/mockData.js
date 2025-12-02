// Simulation des utilisateurs basée sur l'entité User C#
export const mockUsers = [
  {
    id: "550e8400-e29b-41d4-a716-446655440001",
    username: "alice_secure",
    email: "alice@shadowcat.com",
    firstName: "Alice",
    lastName: "Johnson",
    phoneNumber: "+33612345678",
    passwordHash: "$2b$10$...", // Hash simulé
    createdAt: "2024-01-15T10:00:00Z",
    lastSeen: new Date().toISOString(),
    isOnline: true,
    isPhoneVerified: true,
    isEmailVerified: true,
    isActive: true,
    status: "🔐 Chiffrement actif",
    identityKeyPublic: "MCowBQYDK2VwAyEA...", // Ed25519 public key (base64)
    signedPreKeyPublic: "MCowBQYDK2VuAyEA...", // X25519 public key (base64)
    signedPreKeySignature: "SIGNATURE_BASE64...",
    signedPreKeyId: 1,
    avatar: "https://api.dicebear.com/7.x/avataaars/svg?seed=alice"
  },
  {
    id: "550e8400-e29b-41d4-a716-446655440002",
    username: "bob_crypto",
    email: "bob@shadowcat.com",
    firstName: "Bob",
    lastName: "Smith",
    phoneNumber: "+33698765432",
    passwordHash: "$2b$10$...",
    createdAt: "2024-01-20T14:30:00Z",
    lastSeen: "2024-03-19T15:30:00Z",
    isOnline: true,
    isPhoneVerified: true,
    isEmailVerified: true,
    isActive: true,
    status: "🚀 Disponible",
    identityKeyPublic: "MCowBQYDK2VwAyEA...",
    signedPreKeyPublic: "MCowBQYDK2VuAyEA...",
    signedPreKeySignature: "SIGNATURE_BASE64...",
    signedPreKeyId: 2,
    avatar: "https://api.dicebear.com/7.x/avataaars/svg?seed=bob"
  },
  {
    id: "550e8400-e29b-41d4-a716-446655440003",
    username: "charlie_shield",
    email: "charlie@shadowcat.com",
    firstName: "Charlie",
    lastName: "Davis",
    phoneNumber: "+33611223344",
    passwordHash: "$2b$10$...",
    createdAt: "2024-02-01T09:15:00Z",
    lastSeen: "2024-03-19T14:00:00Z",
    isOnline: false,
    isPhoneVerified: true,
    isEmailVerified: false,
    isActive: true,
    status: "🛡️ Mode privé",
    identityKeyPublic: "MCowBQYDK2VwAyEA...",
    signedPreKeyPublic: "MCowBQYDK2VuAyEA...",
    signedPreKeySignature: "SIGNATURE_BASE64...",
    signedPreKeyId: 3,
    avatar: "https://api.dicebear.com/7.x/avataaars/svg?seed=charlie"
  }
];

// Simulation des PreKeyBundles
export const mockPreKeyBundles = [
  {
    id: "bundle-001",
    userId: "550e8400-e29b-41d4-a716-446655440001",
    createdAt: "2024-03-01T00:00:00Z",
    expiresAt: "2024-04-01T00:00:00Z",
    isActive: true,
    oneTimePreKeys: [
      {
        id: "otpk-001",
        preKeyBundleId: "bundle-001",
        publicKey: "MCowBQYDK2VuAyEA...",
        isUsed: false,
        createdAt: "2024-03-01T00:00:00Z"
      },
      {
        id: "otpk-002",
        preKeyBundleId: "bundle-001",
        publicKey: "MCowBQYDK2VuAyEA...",
        isUsed: false,
        createdAt: "2024-03-01T00:00:00Z"
      }
    ]
  }
];

// Messages simulés avec chiffrement Signal
export const mockMessages = [
  {
    id: "msg-001",
    senderId: "550e8400-e29b-41d4-a716-446655440002",
    receiverId: "550e8400-e29b-41d4-a716-446655440001",
    content: "Salut Alice ! Le nouveau protocole de chiffrement est prêt 🔐",
    encryptedContent: "ENCRYPTED_BASE64_CONTENT...",
    timestamp: "2024-03-19T10:00:00Z",
    isRead: true,
    isEncrypted: true,
    messageKeys: {
      ephemeralPublic: "MCowBQYDK2VuAyEA...",
      chainKey: "CHAIN_KEY_BASE64...",
      messageKey: "MESSAGE_KEY_BASE64..."
    }
  },
  {
    id: "msg-002",
    senderId: "550e8400-e29b-41d4-a716-446655440001",
    receiverId: "550e8400-e29b-41d4-a716-446655440002",
    content: "Super Bob ! J'ai testé avec succès. Aucune fuite détectée 💪",
    encryptedContent: "ENCRYPTED_BASE64_CONTENT...",
    timestamp: "2024-03-19T10:05:00Z",
    isRead: true,
    isEncrypted: true,
    messageKeys: {
      ephemeralPublic: "MCowBQYDK2VuAyEA...",
      chainKey: "CHAIN_KEY_BASE64...",
      messageKey: "MESSAGE_KEY_BASE64..."
    }
  },
  {
    id: "msg-003",
    senderId: "550e8400-e29b-41d4-a716-446655440002",
    receiverId: "550e8400-e29b-41d4-a716-446655440001",
    content: "Parfait ! On déploie demain alors ? 🚀",
    encryptedContent: "ENCRYPTED_BASE64_CONTENT...",
    timestamp: "2024-03-19T10:10:00Z",
    isRead: false,
    isEncrypted: true,
    messageKeys: {
      ephemeralPublic: "MCowBQYDK2VuAyEA...",
      chainKey: "CHAIN_KEY_BASE64...",
      messageKey: "MESSAGE_KEY_BASE64..."
    }
  }
];

// Conversations (threads)
export const mockConversations = [
  {
    id: "conv-001",
    participants: ["550e8400-e29b-41d4-a716-446655440001", "550e8400-e29b-41d4-a716-446655440002"],
    lastMessage: mockMessages[2],
    unreadCount: 1,
    isPinned: true,
    encryptionStatus: "verified",
    sessionInfo: {
      rootKey: "ROOT_KEY_BASE64...",
      chainKeys: {
        sending: "SENDING_CHAIN_KEY...",
        receiving: "RECEIVING_CHAIN_KEY..."
      },
      messageNumber: 3
    }
  },
  {
    id: "conv-002",
    participants: ["550e8400-e29b-41d4-a716-446655440001", "550e8400-e29b-41d4-a716-446655440003"],
    lastMessage: {
      content: "Les nouvelles clés ont été générées",
      timestamp: "2024-03-18T16:00:00Z"
    },
    unreadCount: 0,
    isPinned: false,
    encryptionStatus: "verified"
  }
];