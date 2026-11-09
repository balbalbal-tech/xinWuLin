  b1fbba:	55                   	push   rbp
  b1fbbb:	48 89 e5             	mov    rbp,rsp
  b1fbbe:	41 54                	push   r12
  b1fbc0:	53                   	push   rbx
  b1fbc1:	48 83 ec 40          	sub    rsp,0x40
  b1fbc5:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  b1fbc9:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  b1fbd0:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  b1fbd7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b1fbdb:	48 83 c0 60          	add    rax,0x60
  b1fbdf:	ba 20 00 00 00       	mov    edx,0x20
  b1fbe4:	be 00 00 00 00       	mov    esi,0x0
  b1fbe9:	48 89 c7             	mov    rdi,rax
  b1fbec:	e8 77 b6 92 ff       	call   44b268
  b1fbf1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b1fbf5:	48 89 c7             	mov    rdi,rax
  b1fbf8:	e8 55 6d 00 00       	call   b26952
  b1fbfd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b1fc01:	48 83 c0 30          	add    rax,0x30
  b1fc05:	48 89 c7             	mov    rdi,rax
  b1fc08:	e8 ad af ba ff       	call   6cabba
  b1fc0d:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  b1fc11:	48 89 c7             	mov    rdi,rax
  b1fc14:	e8 4f c2 92 ff       	call   44be68
  b1fc19:	48 8d 55 cf          	lea    rdx,[rbp-0x31]
  b1fc1d:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  b1fc21:	48 8d 35 d8 80 98 00 	lea    rsi,[rip+0x9880d8]        # 14a7d00
  b1fc28:	48 89 c7             	mov    rdi,rax
  b1fc2b:	e8 98 c5 92 ff       	call   44c1c8
  b1fc30:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b1fc34:	48 8d 50 30          	lea    rdx,[rax+0x30]
  b1fc38:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  b1fc3c:	48 89 c6             	mov    rsi,rax
  b1fc3f:	48 89 d7             	mov    rdi,rdx
  b1fc42:	e8 f7 ac ba ff       	call   6ca93e
  b1fc47:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  b1fc4d:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  b1fc51:	48 89 c7             	mov    rdi,rax
  b1fc54:	e8 4f c5 92 ff       	call   44c1a8
  b1fc59:	eb 38                	jmp    b1fc93
  b1fc5b:	89 d3                	mov    ebx,edx
  b1fc5d:	49 89 c4             	mov    r12,rax
  b1fc60:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  b1fc64:	48 89 c7             	mov    rdi,rax
  b1fc67:	e8 3c c5 92 ff       	call   44c1a8
  b1fc6c:	4c 89 e0             	mov    rax,r12
  b1fc6f:	48 63 d3             	movsxd rdx,ebx
  b1fc72:	eb 00                	jmp    b1fc74
  b1fc74:	89 d3                	mov    ebx,edx
  b1fc76:	49 89 c4             	mov    r12,rax
  b1fc79:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  b1fc7d:	48 89 c7             	mov    rdi,rax
  b1fc80:	e8 53 c6 92 ff       	call   44c2d8
  b1fc85:	4c 89 e0             	mov    rax,r12
  b1fc88:	48 63 d3             	movsxd rdx,ebx
  b1fc8b:	48 89 c7             	mov    rdi,rax
  b1fc8e:	e8 95 bb 92 ff       	call   44b828
  b1fc93:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  b1fc97:	48 89 c7             	mov    rdi,rax
  b1fc9a:	e8 39 c6 92 ff       	call   44c2d8
  b1fc9f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b1fca3:	48 8b 15 c6 ac 36 01 	mov    rdx,QWORD PTR [rip+0x136acc6]        # 1e8a970
  b1fcaa:	48 89 50 60          	mov    QWORD PTR [rax+0x60],rdx
  b1fcae:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b1fcb2:	48 c7 40 68 00 00 00 	mov    QWORD PTR [rax+0x68],0x0
  b1fcb9:	00
  b1fcba:	48 8d 45 e7          	lea    rax,[rbp-0x19]
  b1fcbe:	48 89 c7             	mov    rdi,rax
  b1fcc1:	e8 a2 c1 92 ff       	call   44be68
  b1fcc6:	48 8d 55 e7          	lea    rdx,[rbp-0x19]
  b1fcca:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  b1fcce:	48 8d 35 46 80 98 00 	lea    rsi,[rip+0x988046]        # 14a7d1b
  b1fcd5:	48 89 c7             	mov    rdi,rax
  b1fcd8:	e8 eb c4 92 ff       	call   44c1c8
  b1fcdd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b1fce1:	48 8d 50 30          	lea    rdx,[rax+0x30]
  b1fce5:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  b1fce9:	48 89 c6             	mov    rsi,rax
  b1fcec:	48 89 d7             	mov    rdi,rdx
  b1fcef:	e8 4a ac ba ff       	call   6ca93e
  b1fcf4:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  b1fcfa:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  b1fcfe:	48 89 c7             	mov    rdi,rax
  b1fd01:	e8 a2 c4 92 ff       	call   44c1a8
  b1fd06:	eb 38                	jmp    b1fd40
  b1fd08:	89 d3                	mov    ebx,edx
  b1fd0a:	49 89 c4             	mov    r12,rax
  b1fd0d:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  b1fd11:	48 89 c7             	mov    rdi,rax
  b1fd14:	e8 8f c4 92 ff       	call   44c1a8
  b1fd19:	4c 89 e0             	mov    rax,r12
  b1fd1c:	48 63 d3             	movsxd rdx,ebx
  b1fd1f:	eb 00                	jmp    b1fd21
  b1fd21:	89 d3                	mov    ebx,edx
  b1fd23:	49 89 c4             	mov    r12,rax
  b1fd26:	48 8d 45 e7          	lea    rax,[rbp-0x19]
  b1fd2a:	48 89 c7             	mov    rdi,rax
  b1fd2d:	e8 a6 c5 92 ff       	call   44c2d8
  b1fd32:	4c 89 e0             	mov    rax,r12
  b1fd35:	48 63 d3             	movsxd rdx,ebx
  b1fd38:	48 89 c7             	mov    rdi,rax
  b1fd3b:	e8 e8 ba 92 ff       	call   44b828
  b1fd40:	48 8d 45 e7          	lea    rax,[rbp-0x19]
  b1fd44:	48 89 c7             	mov    rdi,rax
  b1fd47:	e8 8c c5 92 ff       	call   44c2d8
  b1fd4c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b1fd50:	48 8b 15 b1 cb 36 01 	mov    rdx,QWORD PTR [rip+0x136cbb1]        # 1e8c908
  b1fd57:	48 89 50 70          	mov    QWORD PTR [rax+0x70],rdx
  b1fd5b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b1fd5f:	48 c7 40 78 00 00 00 	mov    QWORD PTR [rax+0x78],0x0
  b1fd66:	00
  b1fd67:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b1fd6b:	48 89 c7             	mov    rdi,rax
  b1fd6e:	e8 37 00 00 00       	call   b1fdaa
  b1fd73:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  b1fd76:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  b1fd7a:	74 07                	je     b1fd83
  b1fd7c:	c7 45 e8 01 00 00 00 	mov    DWORD PTR [rbp-0x18],0x1
  b1fd83:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  b1fd86:	48 83 c4 40          	add    rsp,0x40
  b1fd8a:	5b                   	pop    rbx
  b1fd8b:	41 5c                	pop    r12
  b1fd8d:	c9                   	leave
  b1fd8e:	c3                   	ret
