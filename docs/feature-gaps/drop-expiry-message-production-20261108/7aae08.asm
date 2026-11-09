  7aae08:	55                   	push   rbp
  7aae09:	48 89 e5             	mov    rbp,rsp
  7aae0c:	48 83 ec 10          	sub    rsp,0x10
  7aae10:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7aae14:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aae18:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  7aae1b:	85 c0                	test   eax,eax
  7aae1d:	0f 8e 9e 01 00 00    	jle    7aafc1
  7aae23:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aae27:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  7aae2a:	83 f8 09             	cmp    eax,0x9
  7aae2d:	0f 87 9b 01 00 00    	ja     7aafce
  7aae33:	89 c0                	mov    eax,eax
  7aae35:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  7aae3c:	00
  7aae3d:	48 8d 05 bc a4 c4 00 	lea    rax,[rip+0xc4a4bc]        # 13f5300
  7aae44:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  7aae47:	48 63 d0             	movsxd rdx,eax
  7aae4a:	48 8d 05 af a4 c4 00 	lea    rax,[rip+0xc4a4af]        # 13f5300
  7aae51:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  7aae55:	ff e0                	jmp    rax
  7aae57:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aae5b:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  7aae5e:	83 f8 01             	cmp    eax,0x1
  7aae61:	0f 85 5d 01 00 00    	jne    7aafc4
  7aae67:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aae6b:	8b 40 38             	mov    eax,DWORD PTR [rax+0x38]
  7aae6e:	8d 50 ff             	lea    edx,[rax-0x1]
  7aae71:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aae75:	89 50 38             	mov    DWORD PTR [rax+0x38],edx
  7aae78:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aae7c:	8b 40 38             	mov    eax,DWORD PTR [rax+0x38]
  7aae7f:	85 c0                	test   eax,eax
  7aae81:	0f 8f 40 01 00 00    	jg     7aafc7
  7aae87:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aae8b:	ba 00 00 00 00       	mov    edx,0x0
  7aae90:	be 00 00 00 00       	mov    esi,0x0
  7aae95:	48 89 c7             	mov    rdi,rax
  7aae98:	e8 3b fd ff ff       	call   7aabd8
  7aae9d:	e9 2c 01 00 00       	jmp    7aafce
  7aaea2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaea6:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  7aaea9:	85 c0                	test   eax,eax
  7aaeab:	7e 32                	jle    7aaedf
  7aaead:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaeb1:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  7aaeb4:	8d 50 ff             	lea    edx,[rax-0x1]
  7aaeb7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaebb:	89 50 74             	mov    DWORD PTR [rax+0x74],edx
  7aaebe:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaec2:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  7aaec5:	85 c0                	test   eax,eax
  7aaec7:	7f 16                	jg     7aaedf
  7aaec9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaecd:	c7 40 74 00 00 00 00 	mov    DWORD PTR [rax+0x74],0x0
  7aaed4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaed8:	c7 40 70 ff ff ff ff 	mov    DWORD PTR [rax+0x70],0xffffffff
  7aaedf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaee3:	8b 40 34             	mov    eax,DWORD PTR [rax+0x34]
  7aaee6:	8d 50 ff             	lea    edx,[rax-0x1]
  7aaee9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaeed:	89 50 34             	mov    DWORD PTR [rax+0x34],edx
  7aaef0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaef4:	8b 40 34             	mov    eax,DWORD PTR [rax+0x34]
  7aaef7:	85 c0                	test   eax,eax
  7aaef9:	0f 8f cb 00 00 00    	jg     7aafca
  7aaeff:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf03:	be 00 00 00 00       	mov    esi,0x0
  7aaf08:	48 89 c7             	mov    rdi,rax
  7aaf0b:	e8 ea 0a 00 00       	call   7ab9fa
  7aaf10:	e9 b9 00 00 00       	jmp    7aafce
  7aaf15:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf19:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  7aaf1c:	85 c0                	test   eax,eax
  7aaf1e:	78 32                	js     7aaf52
  7aaf20:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf24:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  7aaf27:	8d 50 ff             	lea    edx,[rax-0x1]
  7aaf2a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf2e:	89 50 74             	mov    DWORD PTR [rax+0x74],edx
  7aaf31:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf35:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  7aaf38:	85 c0                	test   eax,eax
  7aaf3a:	7f 16                	jg     7aaf52
  7aaf3c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf40:	c7 40 74 00 00 00 00 	mov    DWORD PTR [rax+0x74],0x0
  7aaf47:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf4b:	c7 40 70 ff ff ff ff 	mov    DWORD PTR [rax+0x70],0xffffffff
  7aaf52:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf56:	8b 40 34             	mov    eax,DWORD PTR [rax+0x34]
  7aaf59:	8d 50 ff             	lea    edx,[rax-0x1]
  7aaf5c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf60:	89 50 34             	mov    DWORD PTR [rax+0x34],edx
  7aaf63:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf67:	8b 40 34             	mov    eax,DWORD PTR [rax+0x34]
  7aaf6a:	85 c0                	test   eax,eax
  7aaf6c:	7f 5f                	jg     7aafcd
  7aaf6e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf72:	be 00 00 00 00       	mov    esi,0x0
  7aaf77:	48 89 c7             	mov    rdi,rax
  7aaf7a:	e8 7b 0a 00 00       	call   7ab9fa
  7aaf7f:	eb 4d                	jmp    7aafce
  7aaf81:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf85:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  7aaf88:	83 f8 01             	cmp    eax,0x1
  7aaf8b:	75 41                	jne    7aafce
  7aaf8d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf91:	8b 40 38             	mov    eax,DWORD PTR [rax+0x38]
  7aaf94:	8d 50 ff             	lea    edx,[rax-0x1]
  7aaf97:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaf9b:	89 50 38             	mov    DWORD PTR [rax+0x38],edx
  7aaf9e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aafa2:	8b 40 38             	mov    eax,DWORD PTR [rax+0x38]
  7aafa5:	85 c0                	test   eax,eax
  7aafa7:	7f 25                	jg     7aafce
  7aafa9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aafad:	ba 00 00 00 00       	mov    edx,0x0
  7aafb2:	be 00 00 00 00       	mov    esi,0x0
  7aafb7:	48 89 c7             	mov    rdi,rax
  7aafba:	e8 19 fc ff ff       	call   7aabd8
  7aafbf:	eb 0d                	jmp    7aafce
  7aafc1:	90                   	nop
  7aafc2:	eb 0a                	jmp    7aafce
  7aafc4:	90                   	nop
  7aafc5:	eb 07                	jmp    7aafce
  7aafc7:	90                   	nop
  7aafc8:	eb 04                	jmp    7aafce
  7aafca:	90                   	nop
  7aafcb:	eb 01                	jmp    7aafce
  7aafcd:	90                   	nop
  7aafce:	c9                   	leave
  7aafcf:	c3                   	ret
