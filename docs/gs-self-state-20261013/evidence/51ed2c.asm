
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
