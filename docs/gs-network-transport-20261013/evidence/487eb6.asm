Disassembly of section .text:

0000000000487eb6:
  487eb6:	55                   	push   rbp
  487eb7:	48 89 e5             	mov    rbp,rsp
  487eba:	48 83 ec 60          	sub    rsp,0x60
  487ebe:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  487ec2:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  487ec5:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  487ec9:	48 89 4d a0          	mov    QWORD PTR [rbp-0x60],rcx
  487ecd:	48 83 7d a0 05       	cmp    QWORD PTR [rbp-0x60],0x5
  487ed2:	0f 85 bb 00 00 00    	jne    487f93
  487ed8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487edc:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487edf:	89 d6                	mov    esi,edx
  487ee1:	48 89 c7             	mov    rdi,rax
  487ee4:	e8 9f 38 fd ff       	call   45b788
  487ee9:	85 c0                	test   eax,eax
  487eeb:	7e 1f                	jle    487f0c
  487eed:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487ef1:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487ef4:	89 d6                	mov    esi,edx
  487ef6:	48 89 c7             	mov    rdi,rax
  487ef9:	e8 8a 38 fd ff       	call   45b788
  487efe:	3d 07 07 00 00       	cmp    eax,0x707
  487f03:	7f 07                	jg     487f0c
  487f05:	b8 01 00 00 00       	mov    eax,0x1
  487f0a:	eb 05                	jmp    487f11
  487f0c:	b8 00 00 00 00       	mov    eax,0x0
  487f11:	84 c0                	test   al,al
  487f13:	74 74                	je     487f89
  487f15:	8b 05 f5 39 ad 01    	mov    eax,DWORD PTR [rip+0x1ad39f5]        # 1f5b910
  487f1b:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  487f1e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487f22:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487f25:	89 d6                	mov    esi,edx
  487f27:	48 89 c7             	mov    rdi,rax
  487f2a:	e8 59 38 fd ff       	call   45b788
  487f2f:	89 c1                	mov    ecx,eax
  487f31:	48 8b 05 48 3a ad 01 	mov    rax,QWORD PTR [rip+0x1ad3a48]        # 1f5b980
  487f38:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  487f3b:	89 ce                	mov    esi,ecx
  487f3d:	48 89 c7             	mov    rdi,rax
  487f40:	e8 21 5d 1f 00       	call   67dc66
  487f45:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  487f49:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  487f4d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487f51:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487f54:	89 d6                	mov    esi,edx
  487f56:	48 89 c7             	mov    rdi,rax
  487f59:	e8 1c 3e 01 00       	call   49bd7a
  487f5e:	c6 45 e0 20          	mov    BYTE PTR [rbp-0x20],0x20
  487f62:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  487f66:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  487f69:	89 45 e1             	mov    DWORD PTR [rbp-0x1f],eax
  487f6c:	c7 45 e5 00 00 00 00 	mov    DWORD PTR [rbp-0x1b],0x0
  487f73:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  487f77:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  487f7a:	ba 09 00 00 00       	mov    edx,0x9
  487f7f:	48 89 ce             	mov    rsi,rcx
  487f82:	89 c7                	mov    edi,eax
  487f84:	e8 6b de ff ff       	call   485df4
  487f89:	b8 01 00 00 00       	mov    eax,0x1
  487f8e:	e9 d3 00 00 00       	jmp    488066
  487f93:	bf d8 b0 35 01       	mov    edi,0x135b0d8
  487f98:	e8 cb 3f fc ff       	call   44bf68
  487f9d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487fa1:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  487fa4:	ba 01 00 00 00       	mov    edx,0x1
  487fa9:	89 ce                	mov    esi,ecx
  487fab:	48 89 c7             	mov    rdi,rax
  487fae:	e8 2d 3d 01 00       	call   49bce0
  487fb3:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  487fba:	00 
  487fbb:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  487fc2:	00 
  487fc3:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  487fca:	00 
  487fcb:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  487fd2:	00 
  487fd3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487fd7:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487fda:	89 d6                	mov    esi,edx
  487fdc:	48 89 c7             	mov    rdi,rax
  487fdf:	e8 a4 37 fd ff       	call   45b788
  487fe4:	85 c0                	test   eax,eax
  487fe6:	0f 9f c0             	setg   al
  487fe9:	84 c0                	test   al,al
  487feb:	74 2c                	je     488019
  487fed:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487ff1:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487ff4:	89 d6                	mov    esi,edx
  487ff6:	48 89 c7             	mov    rdi,rax
  487ff9:	e8 8a 37 fd ff       	call   45b788
  487ffe:	48 63 c8             	movsxd rcx,eax
  488001:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  488005:	48 8b 05 74 39 ad 01 	mov    rax,QWORD PTR [rip+0x1ad3974]        # 1f5b980
  48800c:	be 00 00 00 00       	mov    esi,0x0
  488011:	48 89 c7             	mov    rdi,rax
  488014:	e8 3d d5 1e 00       	call   675556
  488019:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  48801c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  488020:	89 d6                	mov    esi,edx
  488022:	48 89 c7             	mov    rdi,rax
  488025:	e8 54 e3 ff ff       	call   48637e
  48802a:	48 89 c1             	mov    rcx,rax
  48802d:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  488030:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  488034:	49 89 c8             	mov    r8,rcx
  488037:	89 d1                	mov    ecx,edx
  488039:	48 89 c2             	mov    rdx,rax
  48803c:	be 10 b1 35 01       	mov    esi,0x135b110
  488041:	bf 06 00 00 00       	mov    edi,0x6
  488046:	b8 00 00 00 00       	mov    eax,0x0
  48804b:	e8 4c 82 ad 00       	call   f6029c
  488050:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  488053:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  488057:	89 d6                	mov    esi,edx
  488059:	48 89 c7             	mov    rdi,rax
  48805c:	e8 83 e3 ff ff       	call   4863e4
  488061:	b8 00 00 00 00       	mov    eax,0x0
  488066:	c9                   	leave
  488067:	c3                   	ret
