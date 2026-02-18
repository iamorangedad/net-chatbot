// API配置 - 可以根据环境修改
const API_URL = window.location.hostname === 'localhost' 
    ? 'http://localhost:5000/api/chat'  // 本地开发环境
    : '/api/chat';                       // 生产环境

// 聊天历史
let chatHistory = [];

// DOM元素
const chatMessages = document.getElementById('chatMessages');
const messageInput = document.getElementById('messageInput');
const sendBtn = document.getElementById('sendBtn');

// 添加消息到聊天界面
function addMessage(content, isUser = false) {
    const messageDiv = document.createElement('div');
    messageDiv.className = `message ${isUser ? 'user' : 'bot'}`;
    
    const avatar = document.createElement('div');
    avatar.className = 'message-avatar';
    avatar.textContent = isUser ? '👤' : '🤖';
    
    const messageContent = document.createElement('div');
    messageContent.className = 'message-content';
    messageContent.textContent = content;
    
    messageDiv.appendChild(avatar);
    messageDiv.appendChild(messageContent);
    chatMessages.appendChild(messageDiv);
    
    // 滚动到底部
    chatMessages.scrollTop = chatMessages.scrollHeight;
}

// 显示输入中指示器
function showTypingIndicator() {
    const indicatorDiv = document.createElement('div');
    indicatorDiv.className = 'message bot typing';
    indicatorDiv.id = 'typingIndicator';
    
    const avatar = document.createElement('div');
    avatar.className = 'message-avatar';
    avatar.textContent = '🤖';
    
    const content = document.createElement('div');
    content.className = 'typing-indicator active';
    content.innerHTML = `
        <div class="typing-dots">
            <span></span>
            <span></span>
            <span></span>
        </div>
    `;
    
    indicatorDiv.appendChild(avatar);
    indicatorDiv.appendChild(content);
    chatMessages.appendChild(indicatorDiv);
    chatMessages.scrollTop = chatMessages.scrollHeight;
}

// 隐藏输入中指示器
function hideTypingIndicator() {
    const indicator = document.getElementById('typingIndicator');
    if (indicator) {
        indicator.remove();
    }
}

// 发送消息
async function sendMessage() {
    const message = messageInput.value.trim();
    if (!message) return;
    
    // 禁用输入和按钮
    messageInput.disabled = true;
    sendBtn.disabled = true;
    
    // 添加用户消息
    addMessage(message, true);
    messageInput.value = '';
    
    // 添加到历史记录
    chatHistory.push({ role: 'user', content: message });
    
    // 显示输入中指示器
    showTypingIndicator();
    
    try {
        // 调用API
        const response = await fetch(API_URL, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                message: message,
                history: chatHistory
            })
        });
        
        if (!response.ok) {
            throw new Error('API请求失败');
        }
        
        const data = await response.json();
        
        // 隐藏输入中指示器
        hideTypingIndicator();
        
        // 添加机器人回复
        addMessage(data.reply, false);
        
        // 添加到历史记录
        chatHistory.push({ role: 'assistant', content: data.reply });
        
        // 限制历史记录长度（保留最近20条）
        if (chatHistory.length > 20) {
            chatHistory = chatHistory.slice(-20);
        }
        
    } catch (error) {
        hideTypingIndicator();
        addMessage('抱歉，出现了错误：' + error.message, false);
        console.error('Error:', error);
    } finally {
        // 重新启用输入和按钮
        messageInput.disabled = false;
        sendBtn.disabled = false;
        messageInput.focus();
    }
}

// 事件监听
sendBtn.addEventListener('click', sendMessage);

messageInput.addEventListener('keypress', (e) => {
    if (e.key === 'Enter') {
        sendMessage();
    }
});

// 页面加载完成后聚焦输入框
messageInput.focus();

// 测试API连接
async function testConnection() {
    try {
        const testUrl = API_URL + '/test';
        const response = await fetch(testUrl);
        if (response.ok) {
            console.log('API连接成功');
        }
    } catch (error) {
        console.log('API测试失败:', error);
    }
}

testConnection();
