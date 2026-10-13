
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000051ed2c:
  51ed2c:	55                   	push   rbp
  51ed2d:	48 89 e5             	mov    rbp,rsp
  51ed30:	53                   	push   rbx
  51ed31:	48 83 ec 58          	sub    rsp,0x58
  51ed35:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  51ed39:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  51ed3d:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  51ed41:	48 89 4d b0          	mov    QWORD PTR [rbp-0x50],rcx
  51ed45:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  51ed4c:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  51ed53:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51ed57:	8b 00                	mov    eax,DWORD PTR [rax]
  51ed59:	83 f8 0a             	cmp    eax,0xa
  51ed5c:	0f 87 86 08 00 00    	ja     51f5e8
  51ed62:	89 c0                	mov    eax,eax
  51ed64:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  51ed6b:	00 
  51ed6c:	48 8d 05 ad cf e4 00 	lea    rax,[rip+0xe4cfad]        # 136bd20
  51ed73:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  51ed76:	48 63 d0             	movsxd rdx,eax
  51ed79:	48 8d 05 a0 cf e4 00 	lea    rax,[rip+0xe4cfa0]        # 136bd20
  51ed80:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  51ed84:	ff e0                	jmp    rax
  51ed86:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51ed8a:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51ed8e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51ed92:	48 89 ce             	mov    rsi,rcx
  51ed95:	48 89 c7             	mov    rdi,rax
  51ed98:	e8 d3 0a 00 00       	call   51f870
  51ed9d:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51eda0:	83 7d d0 01          	cmp    DWORD PTR [rbp-0x30],0x1
  51eda4:	0f 94 c0             	sete   al
  51eda7:	84 c0                	test   al,al
  51eda9:	0f 84 c3 01 00 00    	je     51ef72
  51edaf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51edb3:	8b 00                	mov    eax,DWORD PTR [rax]
  51edb5:	8d 50 01             	lea    edx,[rax+0x1]
  51edb8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51edbc:	89 10                	mov    DWORD PTR [rax],edx
  51edbe:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51edc2:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51edc8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51edcc:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51edd3:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  51edd9:	48 8b 05 e8 f6 96 01 	mov    rax,QWORD PTR [rip+0x196f6e8]        # 1e8e4c8
  51ede0:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  51ede7:	89 d6                	mov    esi,edx
  51ede9:	48 89 c7             	mov    rdi,rax
  51edec:	e8 3d c6 f9 ff       	call   4bb42e
  51edf1:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  51edf5:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  51edfa:	0f 84 dd 00 00 00    	je     51eedd
  51ee00:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  51ee04:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  51ee07:	85 c0                	test   eax,eax
  51ee09:	0f 88 ce 00 00 00    	js     51eedd
  51ee0f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  51ee13:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  51ee16:	85 c0                	test   eax,eax
  51ee18:	0f 88 bf 00 00 00    	js     51eedd
  51ee1e:	48 8b 05 43 f1 96 01 	mov    rax,QWORD PTR [rip+0x196f143]        # 1e8df68
  51ee25:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  51ee28:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  51ee2c:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  51ee2f:	48 98                	cdqe
  51ee31:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  51ee38:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  51ee3c:	8b 40 34             	mov    eax,DWORD PTR [rax+0x34]
  51ee3f:	0f b6 d8             	movzx  ebx,al
  51ee42:	48 8b 05 1f f1 96 01 	mov    rax,QWORD PTR [rip+0x196f11f]        # 1e8df68
  51ee49:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  51ee4c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  51ee50:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  51ee53:	48 98                	cdqe
  51ee55:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  51ee5c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  51ee60:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  51ee64:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  51ee68:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  51ee6b:	48 98                	cdqe
  51ee6d:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  51ee74:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  51ee78:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  51ee7b:	89 c1                	mov    ecx,eax
  51ee7d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  51ee81:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  51ee84:	89 c2                	mov    edx,eax
  51ee86:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51ee8a:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51ee91:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  51ee97:	41 89 d8             	mov    r8d,ebx
  51ee9a:	89 c6                	mov    esi,eax
  51ee9c:	48 8b 05 45 db 96 01 	mov    rax,QWORD PTR [rip+0x196db45]        # 1e8c9e8
  51eea3:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  51eeaa:	e8 3d a4 12 00       	call   6492ec
  51eeaf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51eeb3:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51eeba:	48 89 c6             	mov    rsi,rax
  51eebd:	48 8b 05 24 db 96 01 	mov    rax,QWORD PTR [rip+0x196db24]        # 1e8c9e8
  51eec4:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  51eecb:	e8 de 9c 12 00       	call   648bae
  51eed0:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51eed7:	90                   	nop
  51eed8:	e9 31 07 00 00       	jmp    51f60e
  51eedd:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  51eee2:	74 3b                	je     51ef1f
  51eee4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51eee8:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51eeef:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  51eef5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51eef9:	8b 00                	mov    eax,DWORD PTR [rax]
  51eefb:	41 89 d0             	mov    r8d,edx
  51eefe:	89 c1                	mov    ecx,eax
  51ef00:	48 8d 15 59 e9 e4 00 	lea    rdx,[rip+0xe4e959]        # 136d860
  51ef07:	48 8d 35 12 cd e4 00 	lea    rsi,[rip+0xe4cd12]        # 136bc20
  51ef0e:	bf 04 00 00 00       	mov    edi,0x4
  51ef13:	b8 00 00 00 00       	mov    eax,0x0
  51ef18:	e8 7f 13 a4 00       	call   f6029c
  51ef1d:	eb 47                	jmp    51ef66
  51ef1f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  51ef23:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  51ef26:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  51ef2a:	8b 48 74             	mov    ecx,DWORD PTR [rax+0x74]
  51ef2d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  51ef31:	48 8d 98 ac 00 00 00 	lea    rbx,[rax+0xac]
  51ef38:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51ef3c:	8b 00                	mov    eax,DWORD PTR [rax]
  51ef3e:	89 14 24             	mov    DWORD PTR [rsp],edx
  51ef41:	41 89 c9             	mov    r9d,ecx
  51ef44:	49 89 d8             	mov    r8,rbx
  51ef47:	89 c1                	mov    ecx,eax
  51ef49:	48 8d 15 10 e9 e4 00 	lea    rdx,[rip+0xe4e910]        # 136d860
  51ef50:	48 8d 35 e9 cc e4 00 	lea    rsi,[rip+0xe4cce9]        # 136bc40
  51ef57:	bf 04 00 00 00       	mov    edi,0x4
  51ef5c:	b8 00 00 00 00       	mov    eax,0x0
  51ef61:	e8 36 13 a4 00       	call   f6029c
  51ef66:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  51ef6d:	e9 9c 06 00 00       	jmp    51f60e
  51ef72:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  51ef76:	75 4a                	jne    51efc2
  51ef78:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51ef7c:	8b 00                	mov    eax,DWORD PTR [rax]
  51ef7e:	8d 50 01             	lea    edx,[rax+0x1]
  51ef81:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51ef85:	89 10                	mov    DWORD PTR [rax],edx
  51ef87:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51ef8b:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51ef91:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  51ef98:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51ef9c:	8b 00                	mov    eax,DWORD PTR [rax]
  51ef9e:	89 c1                	mov    ecx,eax
  51efa0:	48 8d 15 b9 e8 e4 00 	lea    rdx,[rip+0xe4e8b9]        # 136d860
  51efa7:	48 8d 35 d2 cc e4 00 	lea    rsi,[rip+0xe4ccd2]        # 136bc80
  51efae:	bf 04 00 00 00       	mov    edi,0x4
  51efb3:	b8 00 00 00 00       	mov    eax,0x0
  51efb8:	e8 df 12 a4 00       	call   f6029c
  51efbd:	e9 4c 06 00 00       	jmp    51f60e
  51efc2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51efc6:	8b 00                	mov    eax,DWORD PTR [rax]
  51efc8:	89 c1                	mov    ecx,eax
  51efca:	48 8d 15 8f e8 e4 00 	lea    rdx,[rip+0xe4e88f]        # 136d860
  51efd1:	48 8d 35 ce cc e4 00 	lea    rsi,[rip+0xe4ccce]        # 136bca6
  51efd8:	bf 04 00 00 00       	mov    edi,0x4
  51efdd:	b8 00 00 00 00       	mov    eax,0x0
  51efe2:	e8 b5 12 a4 00       	call   f6029c
  51efe7:	e9 22 06 00 00       	jmp    51f60e
  51efec:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51eff0:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51eff4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51eff8:	48 89 ce             	mov    rsi,rcx
  51effb:	48 89 c7             	mov    rdi,rax
  51effe:	e8 17 21 00 00       	call   52111a
  51f003:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51f006:	83 7d d0 01          	cmp    DWORD PTR [rbp-0x30],0x1
  51f00a:	0f 94 c0             	sete   al
  51f00d:	84 c0                	test   al,al
  51f00f:	74 25                	je     51f036
  51f011:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f015:	8b 00                	mov    eax,DWORD PTR [rax]
  51f017:	8d 50 01             	lea    edx,[rax+0x1]
  51f01a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f01e:	89 10                	mov    DWORD PTR [rax],edx
  51f020:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f024:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f02a:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f031:	e9 d8 05 00 00       	jmp    51f60e
  51f036:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  51f03a:	75 1e                	jne    51f05a
  51f03c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f040:	8b 00                	mov    eax,DWORD PTR [rax]
  51f042:	8d 50 01             	lea    edx,[rax+0x1]
  51f045:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f049:	89 10                	mov    DWORD PTR [rax],edx
  51f04b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f04f:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f055:	e9 b4 05 00 00       	jmp    51f60e
  51f05a:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f061:	e9 a8 05 00 00       	jmp    51f60e
  51f066:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51f06a:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51f06e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f072:	48 89 ce             	mov    rsi,rcx
  51f075:	48 89 c7             	mov    rdi,rax
  51f078:	e8 17 33 00 00       	call   522394
  51f07d:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51f080:	83 7d d0 01          	cmp    DWORD PTR [rbp-0x30],0x1
  51f084:	0f 94 c0             	sete   al
  51f087:	84 c0                	test   al,al
  51f089:	74 25                	je     51f0b0
  51f08b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f08f:	8b 00                	mov    eax,DWORD PTR [rax]
  51f091:	8d 50 01             	lea    edx,[rax+0x1]
  51f094:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f098:	89 10                	mov    DWORD PTR [rax],edx
  51f09a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f09e:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f0a4:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f0ab:	e9 5e 05 00 00       	jmp    51f60e
  51f0b0:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  51f0b4:	75 1e                	jne    51f0d4
  51f0b6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f0ba:	8b 00                	mov    eax,DWORD PTR [rax]
  51f0bc:	8d 50 01             	lea    edx,[rax+0x1]
  51f0bf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f0c3:	89 10                	mov    DWORD PTR [rax],edx
  51f0c5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f0c9:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f0cf:	e9 3a 05 00 00       	jmp    51f60e
  51f0d4:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f0db:	e9 2e 05 00 00       	jmp    51f60e
  51f0e0:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51f0e4:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51f0e8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f0ec:	48 89 ce             	mov    rsi,rcx
  51f0ef:	48 89 c7             	mov    rdi,rax
  51f0f2:	e8 5d 35 00 00       	call   522654
  51f0f7:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51f0fa:	83 7d d0 01          	cmp    DWORD PTR [rbp-0x30],0x1
  51f0fe:	0f 94 c0             	sete   al
  51f101:	84 c0                	test   al,al
  51f103:	74 25                	je     51f12a
  51f105:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f109:	8b 00                	mov    eax,DWORD PTR [rax]
  51f10b:	8d 50 01             	lea    edx,[rax+0x1]
  51f10e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f112:	89 10                	mov    DWORD PTR [rax],edx
  51f114:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f118:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f11e:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f125:	e9 e4 04 00 00       	jmp    51f60e
  51f12a:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  51f12e:	75 1e                	jne    51f14e
  51f130:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f134:	8b 00                	mov    eax,DWORD PTR [rax]
  51f136:	8d 50 01             	lea    edx,[rax+0x1]
  51f139:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f13d:	89 10                	mov    DWORD PTR [rax],edx
  51f13f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f143:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f149:	e9 c0 04 00 00       	jmp    51f60e
  51f14e:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f155:	e9 b4 04 00 00       	jmp    51f60e
  51f15a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f15e:	8b 00                	mov    eax,DWORD PTR [rax]
  51f160:	85 c0                	test   eax,eax
  51f162:	75 4f                	jne    51f1b3
  51f164:	48 8b 05 e5 c0 96 01 	mov    rax,QWORD PTR [rip+0x196c0e5]        # 1e8b250
  51f16b:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  51f16e:	be ff ff ff ff       	mov    esi,0xffffffff
  51f173:	48 8b 05 4e f3 96 01 	mov    rax,QWORD PTR [rip+0x196f34e]        # 1e8e4c8
  51f17a:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  51f181:	e8 4a 97 25 00       	call   7788d0
  51f186:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  51f18a:	48 8b 92 10 00 04 00 	mov    rdx,QWORD PTR [rdx+0x40010]
  51f191:	48 81 c2 80 03 00 00 	add    rdx,0x380
  51f198:	41 89 d8             	mov    r8d,ebx
  51f19b:	89 c1                	mov    ecx,eax
  51f19d:	48 8d 35 1c cb e4 00 	lea    rsi,[rip+0xe4cb1c]        # 136bcc0
  51f1a4:	bf 06 00 00 00       	mov    edi,0x6
  51f1a9:	b8 00 00 00 00       	mov    eax,0x0
  51f1ae:	e8 e9 10 a4 00       	call   f6029c
  51f1b3:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  51f1ba:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51f1be:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51f1c2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f1c6:	48 89 ce             	mov    rsi,rcx
  51f1c9:	48 89 c7             	mov    rdi,rax
  51f1cc:	e8 ad 1b 00 00       	call   520d7e
  51f1d1:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51f1d4:	83 7d d0 01          	cmp    DWORD PTR [rbp-0x30],0x1
  51f1d8:	0f 94 c0             	sete   al
  51f1db:	84 c0                	test   al,al
  51f1dd:	74 2b                	je     51f20a
  51f1df:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f1e3:	8b 00                	mov    eax,DWORD PTR [rax]
  51f1e5:	8d 50 01             	lea    edx,[rax+0x1]
  51f1e8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f1ec:	89 10                	mov    DWORD PTR [rax],edx
  51f1ee:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f1f2:	8b 00                	mov    eax,DWORD PTR [rax]
  51f1f4:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  51f1f7:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f1fb:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f201:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f208:	eb 31                	jmp    51f23b
  51f20a:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  51f20e:	75 24                	jne    51f234
  51f210:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f214:	8b 00                	mov    eax,DWORD PTR [rax]
  51f216:	8d 50 01             	lea    edx,[rax+0x1]
  51f219:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f21d:	89 10                	mov    DWORD PTR [rax],edx
  51f21f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f223:	8b 00                	mov    eax,DWORD PTR [rax]
  51f225:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  51f228:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f22c:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f232:	eb 07                	jmp    51f23b
  51f234:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f23b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f23f:	8b 00                	mov    eax,DWORD PTR [rax]
  51f241:	83 f8 04             	cmp    eax,0x4
  51f244:	0f 84 b1 03 00 00    	je     51f5fb
  51f24a:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  51f251:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  51f258:	eb 04                	jmp    51f25e
  51f25a:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  51f25e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f262:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51f269:	48 8d 90 88 50 00 00 	lea    rdx,[rax+0x5088]
  51f270:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  51f273:	89 c6                	mov    esi,eax
  51f275:	48 89 d7             	mov    rdi,rdx
  51f278:	e8 c9 34 f8 ff       	call   4a2746
  51f27d:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  51f280:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  51f284:	0f 9f c0             	setg   al
  51f287:	84 c0                	test   al,al
  51f289:	75 cf                	jne    51f25a
  51f28b:	48 8b 05 be bf 96 01 	mov    rax,QWORD PTR [rip+0x196bfbe]        # 1e8b250
  51f292:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  51f295:	be ff ff ff ff       	mov    esi,0xffffffff
  51f29a:	48 8b 05 27 f2 96 01 	mov    rax,QWORD PTR [rip+0x196f227]        # 1e8e4c8
  51f2a1:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  51f2a8:	e8 23 96 25 00       	call   7788d0
  51f2ad:	89 c1                	mov    ecx,eax
  51f2af:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f2b3:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51f2ba:	48 8d b0 80 03 00 00 	lea    rsi,[rax+0x380]
  51f2c1:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  51f2c4:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  51f2c7:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  51f2ca:	41 89 c9             	mov    r9d,ecx
  51f2cd:	49 89 f0             	mov    r8,rsi
  51f2d0:	89 d1                	mov    ecx,edx
  51f2d2:	89 c2                	mov    edx,eax
  51f2d4:	48 8d 35 05 ca e4 00 	lea    rsi,[rip+0xe4ca05]        # 136bce0
  51f2db:	bf 06 00 00 00       	mov    edi,0x6
  51f2e0:	b8 00 00 00 00       	mov    eax,0x0
  51f2e5:	e8 b2 0f a4 00       	call   f6029c
  51f2ea:	e9 1f 03 00 00       	jmp    51f60e
  51f2ef:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51f2f3:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51f2f7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f2fb:	48 89 ce             	mov    rsi,rcx
  51f2fe:	48 89 c7             	mov    rdi,rax
  51f301:	e8 fc 36 00 00       	call   522a02
  51f306:	83 f8 01             	cmp    eax,0x1
  51f309:	0f 94 c0             	sete   al
  51f30c:	0f b6 c0             	movzx  eax,al
  51f30f:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51f312:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  51f316:	0f 95 c0             	setne  al
  51f319:	84 c0                	test   al,al
  51f31b:	74 25                	je     51f342
  51f31d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f321:	8b 00                	mov    eax,DWORD PTR [rax]
  51f323:	8d 50 01             	lea    edx,[rax+0x1]
  51f326:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f32a:	89 10                	mov    DWORD PTR [rax],edx
  51f32c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f330:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f336:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f33d:	e9 cc 02 00 00       	jmp    51f60e
  51f342:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  51f346:	0f 85 b2 02 00 00    	jne    51f5fe
  51f34c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f350:	8b 00                	mov    eax,DWORD PTR [rax]
  51f352:	8d 50 01             	lea    edx,[rax+0x1]
  51f355:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f359:	89 10                	mov    DWORD PTR [rax],edx
  51f35b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f35f:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f365:	e9 a4 02 00 00       	jmp    51f60e
  51f36a:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51f36e:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51f372:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f376:	48 89 ce             	mov    rsi,rcx
  51f379:	48 89 c7             	mov    rdi,rax
  51f37c:	e8 fb 38 00 00       	call   522c7c
  51f381:	83 f8 01             	cmp    eax,0x1
  51f384:	0f 94 c0             	sete   al
  51f387:	0f b6 c0             	movzx  eax,al
  51f38a:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51f38d:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  51f391:	0f 95 c0             	setne  al
  51f394:	84 c0                	test   al,al
  51f396:	74 25                	je     51f3bd
  51f398:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f39c:	8b 00                	mov    eax,DWORD PTR [rax]
  51f39e:	8d 50 01             	lea    edx,[rax+0x1]
  51f3a1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f3a5:	89 10                	mov    DWORD PTR [rax],edx
  51f3a7:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f3ab:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f3b1:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f3b8:	e9 51 02 00 00       	jmp    51f60e
  51f3bd:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  51f3c1:	0f 85 3a 02 00 00    	jne    51f601
  51f3c7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f3cb:	8b 00                	mov    eax,DWORD PTR [rax]
  51f3cd:	8d 50 01             	lea    edx,[rax+0x1]
  51f3d0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f3d4:	89 10                	mov    DWORD PTR [rax],edx
  51f3d6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f3da:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f3e0:	e9 29 02 00 00       	jmp    51f60e
  51f3e5:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51f3e9:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51f3ed:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f3f1:	48 89 ce             	mov    rsi,rcx
  51f3f4:	48 89 c7             	mov    rdi,rax
  51f3f7:	e8 38 39 00 00       	call   522d34
  51f3fc:	83 f8 01             	cmp    eax,0x1
  51f3ff:	0f 94 c0             	sete   al
  51f402:	0f b6 c0             	movzx  eax,al
  51f405:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51f408:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  51f40c:	0f 95 c0             	setne  al
  51f40f:	84 c0                	test   al,al
  51f411:	74 25                	je     51f438
  51f413:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f417:	8b 00                	mov    eax,DWORD PTR [rax]
  51f419:	8d 50 01             	lea    edx,[rax+0x1]
  51f41c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f420:	89 10                	mov    DWORD PTR [rax],edx
  51f422:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f426:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f42c:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f433:	e9 d6 01 00 00       	jmp    51f60e
  51f438:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  51f43c:	0f 85 c2 01 00 00    	jne    51f604
  51f442:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f446:	8b 00                	mov    eax,DWORD PTR [rax]
  51f448:	8d 50 01             	lea    edx,[rax+0x1]
  51f44b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f44f:	89 10                	mov    DWORD PTR [rax],edx
  51f451:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f455:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f45b:	e9 ae 01 00 00       	jmp    51f60e
  51f460:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51f464:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51f468:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f46c:	48 89 ce             	mov    rsi,rcx
  51f46f:	48 89 c7             	mov    rdi,rax
  51f472:	e8 4f 3a 00 00       	call   522ec6
  51f477:	83 f8 01             	cmp    eax,0x1
  51f47a:	0f 94 c0             	sete   al
  51f47d:	0f b6 c0             	movzx  eax,al
  51f480:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51f483:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  51f487:	0f 95 c0             	setne  al
  51f48a:	84 c0                	test   al,al
  51f48c:	74 46                	je     51f4d4
  51f48e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f492:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  51f499:	48 89 c6             	mov    rsi,rax
  51f49c:	48 8b 05 45 d5 96 01 	mov    rax,QWORD PTR [rip+0x196d545]        # 1e8c9e8
  51f4a3:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  51f4aa:	e8 93 07 13 00       	call   64fc42
  51f4af:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f4b3:	8b 00                	mov    eax,DWORD PTR [rax]
  51f4b5:	8d 50 01             	lea    edx,[rax+0x1]
  51f4b8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f4bc:	89 10                	mov    DWORD PTR [rax],edx
  51f4be:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f4c2:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f4c8:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f4cf:	e9 3a 01 00 00       	jmp    51f60e
  51f4d4:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  51f4d8:	0f 85 29 01 00 00    	jne    51f607
  51f4de:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f4e2:	8b 00                	mov    eax,DWORD PTR [rax]
  51f4e4:	8d 50 01             	lea    edx,[rax+0x1]
  51f4e7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f4eb:	89 10                	mov    DWORD PTR [rax],edx
  51f4ed:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f4f1:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f4f7:	e9 12 01 00 00       	jmp    51f60e
  51f4fc:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51f500:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51f504:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f508:	48 89 ce             	mov    rsi,rcx
  51f50b:	48 89 c7             	mov    rdi,rax
  51f50e:	e8 ef 1d 00 00       	call   521302
  51f513:	83 f8 01             	cmp    eax,0x1
  51f516:	0f 94 c0             	sete   al
  51f519:	0f b6 c0             	movzx  eax,al
  51f51c:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51f51f:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  51f523:	0f 95 c0             	setne  al
  51f526:	84 c0                	test   al,al
  51f528:	74 25                	je     51f54f
  51f52a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f52e:	8b 00                	mov    eax,DWORD PTR [rax]
  51f530:	8d 50 01             	lea    edx,[rax+0x1]
  51f533:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f537:	89 10                	mov    DWORD PTR [rax],edx
  51f539:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f53d:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f543:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f54a:	e9 bf 00 00 00       	jmp    51f60e
  51f54f:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  51f553:	0f 85 b1 00 00 00    	jne    51f60a
  51f559:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f55d:	8b 00                	mov    eax,DWORD PTR [rax]
  51f55f:	8d 50 01             	lea    edx,[rax+0x1]
  51f562:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f566:	89 10                	mov    DWORD PTR [rax],edx
  51f568:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f56c:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f572:	e9 97 00 00 00       	jmp    51f60e
  51f577:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51f57b:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51f57f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f583:	48 89 ce             	mov    rsi,rcx
  51f586:	48 89 c7             	mov    rdi,rax
  51f589:	e8 54 1e 00 00       	call   5213e2
  51f58e:	83 f8 01             	cmp    eax,0x1
  51f591:	0f 94 c0             	sete   al
  51f594:	0f b6 c0             	movzx  eax,al
  51f597:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51f59a:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  51f59e:	0f 95 c0             	setne  al
  51f5a1:	84 c0                	test   al,al
  51f5a3:	74 22                	je     51f5c7
  51f5a5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f5a9:	8b 00                	mov    eax,DWORD PTR [rax]
  51f5ab:	8d 50 01             	lea    edx,[rax+0x1]
  51f5ae:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f5b2:	89 10                	mov    DWORD PTR [rax],edx
  51f5b4:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f5b8:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f5be:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f5c5:	eb 47                	jmp    51f60e
  51f5c7:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  51f5cb:	75 40                	jne    51f60d
  51f5cd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f5d1:	8b 00                	mov    eax,DWORD PTR [rax]
  51f5d3:	8d 50 01             	lea    edx,[rax+0x1]
  51f5d6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f5da:	89 10                	mov    DWORD PTR [rax],edx
  51f5dc:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  51f5e0:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  51f5e6:	eb 26                	jmp    51f60e
  51f5e8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f5ec:	c7 00 0b 00 00 00    	mov    DWORD PTR [rax],0xb
  51f5f2:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  51f5f9:	eb 13                	jmp    51f60e
  51f5fb:	90                   	nop
  51f5fc:	eb 10                	jmp    51f60e
  51f5fe:	90                   	nop
  51f5ff:	eb 0d                	jmp    51f60e
  51f601:	90                   	nop
  51f602:	eb 0a                	jmp    51f60e
  51f604:	90                   	nop
  51f605:	eb 07                	jmp    51f60e
  51f607:	90                   	nop
  51f608:	eb 04                	jmp    51f60e
  51f60a:	90                   	nop
  51f60b:	eb 01                	jmp    51f60e
  51f60d:	90                   	nop
  51f60e:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  51f612:	75 25                	jne    51f639
  51f614:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51f618:	8b 00                	mov    eax,DWORD PTR [rax]
  51f61a:	89 c1                	mov    ecx,eax
  51f61c:	48 8d 15 3d e2 e4 00 	lea    rdx,[rip+0xe4e23d]        # 136d860
  51f623:	48 8d 35 e0 c6 e4 00 	lea    rsi,[rip+0xe4c6e0]        # 136bd0a
  51f62a:	bf 04 00 00 00       	mov    edi,0x4
  51f62f:	b8 00 00 00 00       	mov    eax,0x0
  51f634:	e8 63 0c a4 00       	call   f6029c
  51f639:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  51f63c:	48 83 c4 58          	add    rsp,0x58
  51f640:	5b                   	pop    rbx
  51f641:	c9                   	leave
  51f642:	c3                   	ret
