# .NET Chatbot Application

简单的.NET Chatbot应用，前后端分离，调用Azure OpenAI API，支持Kubernetes部署。

## 项目结构

```
net-chatbot/
├── backend/                 # .NET 8 Web API
│   ├── Controllers/
│   ├── Services/
│   ├── Models/
│   ├── appsettings.json
│   └── Program.cs
├── frontend/                # 前端页面
│   ├── index.html
│   └── app.js
├── docker/                  # Docker配置
│   ├── Dockerfile.backend
│   └── docker-compose.yml
├── k8s/                     # Kubernetes配置
│   ├── namespace.yaml
│   ├── configmap.yaml
│   ├── deployment.yaml
│   ├── service.yaml
│   └── ingress.yaml
└── README.md
```

## 快速开始

### 1. 本地开发

```bash
# 启动后端
cd backend
dotnet run

# 打开前端（直接用浏览器打开 frontend/index.html）
```

### 2. Docker本地运行

```bash
docker-compose -f docker/docker-compose.yml up --build
```

### 3. 部署到Kubernetes

```bash
# 应用所有K8s配置
kubectl apply -f k8s/
```

## Azure OpenAI配置

在`appsettings.json`中配置：

```json
{
  "AzureOpenAI": {
    "Endpoint": "https://your-resource.openai.azure.com/",
    "ApiKey": "your-api-key",
    "DeploymentName": "gpt-35-turbo"
  }
}
```

或使用环境变量：

```bash
export AZURE_OPENAI_ENDPOINT="https://your-resource.openai.azure.com/"
export AZURE_OPENAI_API_KEY="your-api-key"
export AZURE_OPENAI_DEPLOYMENT="gpt-35-turbo"
```

## 技术栈

- **后端**: .NET 8 Web API
- **前端**: HTML5 + Vanilla JavaScript
- **AI**: Azure OpenAI GPT-3.5/4
- **容器化**: Docker
- **编排**: Kubernetes
