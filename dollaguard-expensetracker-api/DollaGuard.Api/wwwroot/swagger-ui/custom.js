// Custom Swagger UI JavaScript for DollaGuard API

(function () {
    'use strict';

    // Wait for Swagger UI to be ready
    function waitForSwaggerUI() {
        if (typeof SwaggerUIBundle !== 'undefined') {
            initCustomFeatures();
        } else {
            setTimeout(waitForSwaggerUI, 100);
        }
    }

    function initCustomFeatures() {
        // Add custom examples to request bodies
        addCustomExamples();

        // Enhance authentication display
        enhanceAuthenticationDisplay();

        // Add helpful tooltips
        addTooltips();

        // Improve response examples
        enhanceResponseExamples();
    }

    function addCustomExamples() {
        // Wait for operations to be rendered
        setTimeout(() => {
            const operations = document.querySelectorAll('.opblock');

            operations.forEach(operation => {
                const operationId = operation.querySelector('.opblock-summary-operation-id');
                if (operationId) {
                    const opId = operationId.textContent.trim();
                    addExamplesForOperation(operation, opId);
                }
            });
        }, 1000);
    }

    function addExamplesForOperation(operation, operationId) {
        const examples = getExamplesForOperation(operationId);
        if (examples) {
            const bodyParam = operation.querySelector('.body-param__text');
            if (bodyParam) {
                const exampleDiv = document.createElement('div');
                exampleDiv.className = 'custom-example';
                exampleDiv.innerHTML = `
                    <div class="example-header">
                        <strong>💡 Example Request:</strong>
                    </div>
                    <pre class="example-body">${JSON.stringify(examples, null, 2)}</pre>
                `;
                exampleDiv.style.cssText = `
                    margin: 10px 0;
                    padding: 15px;
                    background: #f8f9fa;
                    border: 1px solid #e9ecef;
                    border-radius: 4px;
                    border-left: 4px solid #667eea;
                `;

                const exampleHeader = exampleDiv.querySelector('.example-header');
                exampleHeader.style.cssText = `
                    color: #667eea;
                    font-weight: 600;
                    margin-bottom: 10px;
                `;

                const exampleBody = exampleDiv.querySelector('.example-body');
                exampleBody.style.cssText = `
                    background: #fff;
                    padding: 10px;
                    border-radius: 4px;
                    border: 1px solid #dee2e6;
                    overflow-x: auto;
                    font-size: 12px;
                    line-height: 1.4;
                `;

                bodyParam.parentNode.insertBefore(exampleDiv, bodyParam.nextSibling);
            }
        }
    }

    function getExamplesForOperation(operationId) {
        const examples = {
            'POST /api/auth/register': {
                email: "john.doe@example.com",
                firstName: "John",
                lastName: "Doe",
                password: "securePassword123"
            },
            'POST /api/auth/login': {
                email: "john.doe@example.com",
                password: "securePassword123"
            },
            'POST /api/bankingaccount': {
                accountName: "Main Checking",
                institutionName: "Wealthsimple",
                accountType: "Checking",
                provider: "Wealthsimple Trade",
                accountNumber: "1234567890",
                routingNumber: "0987654321",
                currentBalance: 2500.50
            },
            'PUT /api/bankingaccount/{id}': {
                accountName: "Updated Account Name",
                institutionName: "Updated Institution",
                accountType: "Investment",
                currentBalance: 7500.00,
                isActive: true
            },
            'POST /api/expense': {
                bankingAccountId: "456e7890-e89b-12d3-a456-426614174000",
                description: "Grocery shopping",
                amount: 125.50,
                currency: "CAD",
                transactionDate: "2024-01-15T10:30:00Z",
                category: "Food & Dining",
                merchant: "Walmart",
                transactionType: "Debit",
                notes: "Weekly groceries",
                isRecurring: false
            },
            'PUT /api/expense/{id}': {
                description: "Updated grocery shopping",
                amount: 135.75,
                category: "Food & Dining",
                merchant: "Walmart",
                notes: "Updated weekly groceries",
                isRecurring: true,
                recurrencePattern: "Weekly"
            }
        };

        return examples[operationId];
    }

    function enhanceAuthenticationDisplay() {
        // Add authentication info to the top
        const authSection = document.querySelector('.scheme-container');
        if (authSection) {
            const authInfo = document.createElement('div');
            authInfo.className = 'auth-info';
            authInfo.innerHTML = `
                <div class="auth-info-header">
                    <strong>🔐 Authentication Required</strong>
                </div>
                <div class="auth-info-content">
                    <p>Most endpoints require a valid JWT token. To get a token:</p>
                    <ol>
                        <li>Use the <strong>POST /api/auth/register</strong> endpoint to create an account</li>
                        <li>Use the <strong>POST /api/auth/login</strong> endpoint to get your JWT token</li>
                        <li>Click the <strong>Authorize</strong> button above and enter: <code>Bearer YOUR_JWT_TOKEN</code></li>
                    </ol>
                    <p><strong>Note:</strong> Replace <code>YOUR_JWT_TOKEN</code> with the actual token from the login response.</p>
                </div>
            `;

            authInfo.style.cssText = `
                margin: 20px 0;
                padding: 20px;
                background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                color: white;
                border-radius: 8px;
                box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
            `;

            const authInfoHeader = authInfo.querySelector('.auth-info-header');
            authInfoHeader.style.cssText = `
                font-size: 18px;
                margin-bottom: 15px;
                color: white;
            `;

            const authInfoContent = authInfo.querySelector('.auth-info-content');
            authInfoContent.style.cssText = `
                line-height: 1.6;
            `;

            authInfoContent.querySelectorAll('code').forEach(code => {
                code.style.cssText = `
                    background: rgba(255, 255, 255, 0.2);
                    padding: 2px 6px;
                    border-radius: 4px;
                    font-family: monospace;
                `;
            });

            authSection.parentNode.insertBefore(authInfo, authSection);
        }
    }

    function addTooltips() {
        // Add helpful tooltips to various elements
        const tooltips = [
            {
                selector: '.opblock-summary-path',
                text: 'Click to expand/collapse this endpoint'
            },
            {
                selector: '.try-out__btn',
                text: 'Click to enable testing this endpoint'
            },
            {
                selector: '.execute-wrapper .btn.execute',
                text: 'Click to send the request and see the response'
            }
        ];

        tooltips.forEach(tooltip => {
            const elements = document.querySelectorAll(tooltip.selector);
            elements.forEach(element => {
                element.title = tooltip.text;
            });
        });
    }

    function enhanceResponseExamples() {
        // Add response examples for common status codes
        const responseExamples = {
            '200': {
                description: 'Success - Request completed successfully',
                example: 'Data returned as expected'
            },
            '201': {
                description: 'Created - Resource created successfully',
                example: 'New resource created and returned'
            },
            '400': {
                description: 'Bad Request - Invalid input data',
                example: 'Validation errors or missing required fields'
            },
            '401': {
                description: 'Unauthorized - Authentication required',
                example: 'Missing or invalid JWT token'
            },
            '404': {
                description: 'Not Found - Resource not found',
                example: 'Requested resource does not exist'
            },
            '500': {
                description: 'Internal Server Error - Server error',
                example: 'Unexpected server error occurred'
            }
        };

        // Apply examples to response sections
        setTimeout(() => {
            Object.keys(responseExamples).forEach(statusCode => {
                const statusElements = document.querySelectorAll(`.response-col_status.response-${statusCode}`);
                statusElements.forEach(element => {
                    const example = responseExamples[statusCode];
                    element.title = `${example.description}\n\nExample: ${example.example}`;
                });
            });
        }, 1500);
    }

    // Initialize when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', waitForSwaggerUI);
    } else {
        waitForSwaggerUI();
    }

    // Also listen for Swagger UI updates
    const observer = new MutationObserver(function (mutations) {
        mutations.forEach(function (mutation) {
            if (mutation.type === 'childList' && mutation.addedNodes.length > 0) {
                // Check if new operations were added
                const newOperations = mutation.target.querySelectorAll('.opblock');
                if (newOperations.length > 0) {
                    setTimeout(initCustomFeatures, 500);
                }
            }
        });
    });

    // Start observing when the page loads
    setTimeout(() => {
        const swaggerContainer = document.querySelector('#swagger-ui');
        if (swaggerContainer) {
            observer.observe(swaggerContainer, { childList: true, subtree: true });
        }
    }, 1000);

})();
