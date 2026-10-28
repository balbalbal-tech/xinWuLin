
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000068ed54:
  68ed54:	55                   	push   rbp
  68ed55:	48 89 e5             	mov    rbp,rsp
  68ed58:	41 55                	push   r13
  68ed5a:	41 54                	push   r12
  68ed5c:	53                   	push   rbx
  68ed5d:	48 83 ec 38          	sub    rsp,0x38
  68ed61:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  68ed65:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68ed69:	48 89 c7             	mov    rdi,rax
  68ed6c:	e8 45 ff ff ff       	call   68ecb6
  68ed71:	ba 00 00 00 00       	mov    edx,0x0
  68ed76:	be 00 00 00 00       	mov    esi,0x0
  68ed7b:	48 8d 3d 7e 21 d2 00 	lea    rdi,[rip+0xd2217e]        # 13b0f00
  68ed82:	e8 4d b3 8c 00       	call   f5a0d4
  68ed87:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68ed8b:	48 89 02             	mov    QWORD PTR [rdx],rax
  68ed8e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68ed92:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ed95:	48 85 c0             	test   rax,rax
  68ed98:	75 1b                	jne    68edb5
  68ed9a:	48 8d 3d 7f 21 d2 00 	lea    rdi,[rip+0xd2217f]        # 13b0f20
  68eda1:	b8 00 00 00 00       	mov    eax,0x0
  68eda6:	e8 bd c0 db ff       	call   44ae68
  68edab:	b8 00 00 00 00       	mov    eax,0x0
  68edb0:	e9 4e 05 00 00       	jmp    68f303
  68edb5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68edb9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68edbc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68edbf:	48 83 c0 28          	add    rax,0x28
  68edc3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68edc6:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68edca:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  68edcd:	48 89 d7             	mov    rdi,rdx
  68edd0:	ff d0                	call   rax
  68edd2:	8d 50 ff             	lea    edx,[rax-0x1]
  68edd5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68edd9:	89 50 40             	mov    DWORD PTR [rax+0x40],edx
  68eddc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68ede0:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  68ede3:	85 c0                	test   eax,eax
  68ede5:	7f 0a                	jg     68edf1
  68ede7:	b8 01 00 00 00       	mov    eax,0x1
  68edec:	e9 12 05 00 00       	jmp    68f303
  68edf1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68edf5:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  68edf8:	48 63 d8             	movsxd rbx,eax
  68edfb:	48 6b c3 5c          	imul   rax,rbx,0x5c
  68edff:	48 89 c7             	mov    rdi,rax
  68ee02:	e8 f9 61 cc 00       	call   1355000
  68ee07:	49 89 c5             	mov    r13,rax
  68ee0a:	4c 89 e8             	mov    rax,r13
  68ee0d:	49 89 c4             	mov    r12,rax
  68ee10:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  68ee14:	48 89 c3             	mov    rbx,rax
  68ee17:	eb 10                	jmp    68ee29
  68ee19:	4c 89 e7             	mov    rdi,r12
  68ee1c:	e8 8f 62 00 00       	call   6950b0
  68ee21:	49 83 c4 5c          	add    r12,0x5c
  68ee25:	48 83 eb 01          	sub    rbx,0x1
  68ee29:	48 83 fb ff          	cmp    rbx,0xffffffffffffffff
  68ee2d:	0f 95 c0             	setne  al
  68ee30:	84 c0                	test   al,al
  68ee32:	75 e5                	jne    68ee19
  68ee34:	4c 89 ea             	mov    rdx,r13
  68ee37:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68ee3b:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  68ee3f:	c7 45 d4 02 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x2
  68ee46:	e9 9b 04 00 00       	jmp    68f2e6
  68ee4b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68ee4f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ee52:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ee55:	48 83 c0 48          	add    rax,0x48
  68ee59:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ee5c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68ee60:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68ee63:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  68ee67:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68ee6a:	41 b9 01 00 00 00    	mov    r9d,0x1
  68ee70:	49 89 d0             	mov    r8,rdx
  68ee73:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  68ee78:	48 8d 15 c8 20 d2 00 	lea    rdx,[rip+0xd220c8]        # 13b0f47
  68ee7f:	48 89 df             	mov    rdi,rbx
  68ee82:	ff d0                	call   rax
  68ee84:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  68ee87:	85 c0                	test   eax,eax
  68ee89:	7e 0a                	jle    68ee95
  68ee8b:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  68ee8e:	3d ff ff 00 00       	cmp    eax,0xffff
  68ee93:	7e 2a                	jle    68eebf
  68ee95:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  68ee98:	48 8b 05 21 e3 7f 01 	mov    rax,QWORD PTR [rip+0x17fe321]        # 1e8d1c0
  68ee9f:	48 8d 80 00 4d 03 00 	lea    rax,[rax+0x34d00]
  68eea6:	89 d6                	mov    esi,edx
  68eea8:	48 89 c7             	mov    rdi,rax
  68eeab:	b8 00 00 00 00       	mov    eax,0x0
  68eeb0:	e8 b3 bf db ff       	call   44ae68
  68eeb5:	b8 00 00 00 00       	mov    eax,0x0
  68eeba:	e9 44 04 00 00       	jmp    68f303
  68eebf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68eec3:	48 8d 50 10          	lea    rdx,[rax+0x10]
  68eec7:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  68eecb:	48 89 c6             	mov    rsi,rax
  68eece:	48 89 d7             	mov    rdi,rdx
  68eed1:	e8 9a 48 e6 ff       	call   4f3770
  68eed6:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68eeda:	8b 52 44             	mov    edx,DWORD PTR [rdx+0x44]
  68eedd:	89 10                	mov    DWORD PTR [rax],edx
  68eedf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68eee3:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  68eee7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68eeeb:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  68eeee:	48 98                	cdqe
  68eef0:	48 6b c0 5c          	imul   rax,rax,0x5c
  68eef4:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  68eef8:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  68eefc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68ef00:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ef03:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ef06:	48 83 c0 30          	add    rax,0x30
  68ef0a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ef0d:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  68ef11:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68ef15:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68ef18:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68ef1b:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  68ef22:	41 b9 20 00 00 00    	mov    r9d,0x20
  68ef28:	49 89 c8             	mov    r8,rcx
  68ef2b:	48 8d 0d 18 20 d2 00 	lea    rcx,[rip+0xd22018]        # 13b0f4a
  68ef32:	48 8d 15 12 20 d2 00 	lea    rdx,[rip+0xd22012]        # 13b0f4b
  68ef39:	48 89 df             	mov    rdi,rbx
  68ef3c:	ff d0                	call   rax
  68ef3e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68ef42:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ef45:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ef48:	48 83 c0 48          	add    rax,0x48
  68ef4c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ef4f:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68ef53:	48 8d 4a 20          	lea    rcx,[rdx+0x20]
  68ef57:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68ef5b:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68ef5e:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68ef61:	41 b9 01 00 00 00    	mov    r9d,0x1
  68ef67:	49 89 c8             	mov    r8,rcx
  68ef6a:	b9 00 00 00 00       	mov    ecx,0x0
  68ef6f:	48 8d 15 da 1f d2 00 	lea    rdx,[rip+0xd21fda]        # 13b0f50
  68ef76:	48 89 df             	mov    rdi,rbx
  68ef79:	ff d0                	call   rax
  68ef7b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68ef7f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ef82:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ef85:	48 83 c0 48          	add    rax,0x48
  68ef89:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68ef8c:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68ef90:	48 8d 4a 24          	lea    rcx,[rdx+0x24]
  68ef94:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68ef98:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68ef9b:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68ef9e:	41 b9 01 00 00 00    	mov    r9d,0x1
  68efa4:	49 89 c8             	mov    r8,rcx
  68efa7:	b9 00 00 00 00       	mov    ecx,0x0
  68efac:	48 8d 15 a2 1f d2 00 	lea    rdx,[rip+0xd21fa2]        # 13b0f55
  68efb3:	48 89 df             	mov    rdi,rbx
  68efb6:	ff d0                	call   rax
  68efb8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68efbc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68efbf:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68efc2:	48 83 c0 48          	add    rax,0x48
  68efc6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68efc9:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68efcd:	48 8d 4a 28          	lea    rcx,[rdx+0x28]
  68efd1:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68efd5:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68efd8:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68efdb:	41 b9 01 00 00 00    	mov    r9d,0x1
  68efe1:	49 89 c8             	mov    r8,rcx
  68efe4:	b9 00 00 00 00       	mov    ecx,0x0
  68efe9:	48 8d 15 6e 1f d2 00 	lea    rdx,[rip+0xd21f6e]        # 13b0f5e
  68eff0:	48 89 df             	mov    rdi,rbx
  68eff3:	ff d0                	call   rax
  68eff5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68eff9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68effc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68efff:	48 83 c0 48          	add    rax,0x48
  68f003:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f006:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f00a:	48 8d 4a 2c          	lea    rcx,[rdx+0x2c]
  68f00e:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f012:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f015:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f018:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f01e:	49 89 c8             	mov    r8,rcx
  68f021:	b9 00 00 00 00       	mov    ecx,0x0
  68f026:	48 8d 15 38 1f d2 00 	lea    rdx,[rip+0xd21f38]        # 13b0f65
  68f02d:	48 89 df             	mov    rdi,rbx
  68f030:	ff d0                	call   rax
  68f032:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f036:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f039:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f03c:	48 83 c0 48          	add    rax,0x48
  68f040:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f043:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f047:	48 8d 4a 30          	lea    rcx,[rdx+0x30]
  68f04b:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f04f:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f052:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f055:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f05b:	49 89 c8             	mov    r8,rcx
  68f05e:	b9 00 00 00 00       	mov    ecx,0x0
  68f063:	48 8d 15 01 1f d2 00 	lea    rdx,[rip+0xd21f01]        # 13b0f6b
  68f06a:	48 89 df             	mov    rdi,rbx
  68f06d:	ff d0                	call   rax
  68f06f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f073:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f076:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f079:	48 83 c0 48          	add    rax,0x48
  68f07d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f080:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f084:	48 8d 4a 34          	lea    rcx,[rdx+0x34]
  68f088:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f08c:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f08f:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f092:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f098:	49 89 c8             	mov    r8,rcx
  68f09b:	b9 00 00 00 00       	mov    ecx,0x0
  68f0a0:	48 8d 15 cb 1e d2 00 	lea    rdx,[rip+0xd21ecb]        # 13b0f72
  68f0a7:	48 89 df             	mov    rdi,rbx
  68f0aa:	ff d0                	call   rax
  68f0ac:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f0b0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f0b3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f0b6:	48 83 c0 48          	add    rax,0x48
  68f0ba:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f0bd:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f0c1:	48 8d 4a 38          	lea    rcx,[rdx+0x38]
  68f0c5:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f0c9:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f0cc:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f0cf:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f0d5:	49 89 c8             	mov    r8,rcx
  68f0d8:	b9 00 00 00 00       	mov    ecx,0x0
  68f0dd:	48 8d 15 9c 1e d2 00 	lea    rdx,[rip+0xd21e9c]        # 13b0f80
  68f0e4:	48 89 df             	mov    rdi,rbx
  68f0e7:	ff d0                	call   rax
  68f0e9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f0ed:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f0f0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f0f3:	48 83 c0 48          	add    rax,0x48
  68f0f7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f0fa:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f0fe:	48 8d 4a 3c          	lea    rcx,[rdx+0x3c]
  68f102:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f106:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f109:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f10c:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f112:	49 89 c8             	mov    r8,rcx
  68f115:	b9 00 00 00 00       	mov    ecx,0x0
  68f11a:	48 8d 15 6c 1e d2 00 	lea    rdx,[rip+0xd21e6c]        # 13b0f8d
  68f121:	48 89 df             	mov    rdi,rbx
  68f124:	ff d0                	call   rax
  68f126:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f12a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f12d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f130:	48 83 c0 48          	add    rax,0x48
  68f134:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f137:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f13b:	48 8d 4a 40          	lea    rcx,[rdx+0x40]
  68f13f:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f143:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f146:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f149:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f14f:	49 89 c8             	mov    r8,rcx
  68f152:	b9 00 00 00 00       	mov    ecx,0x0
  68f157:	48 8d 15 3c 1e d2 00 	lea    rdx,[rip+0xd21e3c]        # 13b0f9a
  68f15e:	48 89 df             	mov    rdi,rbx
  68f161:	ff d0                	call   rax
  68f163:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f167:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f16a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f16d:	48 83 c0 48          	add    rax,0x48
  68f171:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f174:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f178:	48 8d 4a 44          	lea    rcx,[rdx+0x44]
  68f17c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f180:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f183:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f186:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f18c:	49 89 c8             	mov    r8,rcx
  68f18f:	b9 00 00 00 00       	mov    ecx,0x0
  68f194:	48 8d 15 0c 1e d2 00 	lea    rdx,[rip+0xd21e0c]        # 13b0fa7
  68f19b:	48 89 df             	mov    rdi,rbx
  68f19e:	ff d0                	call   rax
  68f1a0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f1a4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f1a7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f1aa:	48 83 c0 48          	add    rax,0x48
  68f1ae:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f1b1:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f1b5:	48 8d 4a 48          	lea    rcx,[rdx+0x48]
  68f1b9:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f1bd:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f1c0:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f1c3:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f1c9:	49 89 c8             	mov    r8,rcx
  68f1cc:	b9 00 00 00 00       	mov    ecx,0x0
  68f1d1:	48 8d 15 dc 1d d2 00 	lea    rdx,[rip+0xd21ddc]        # 13b0fb4
  68f1d8:	48 89 df             	mov    rdi,rbx
  68f1db:	ff d0                	call   rax
  68f1dd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f1e1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f1e4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f1e7:	48 83 c0 48          	add    rax,0x48
  68f1eb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f1ee:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f1f2:	48 8d 4a 4c          	lea    rcx,[rdx+0x4c]
  68f1f6:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f1fa:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f1fd:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f200:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f206:	49 89 c8             	mov    r8,rcx
  68f209:	b9 00 00 00 00       	mov    ecx,0x0
  68f20e:	48 8d 15 a6 1d d2 00 	lea    rdx,[rip+0xd21da6]        # 13b0fbb
  68f215:	48 89 df             	mov    rdi,rbx
  68f218:	ff d0                	call   rax
  68f21a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f21e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f221:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f224:	48 83 c0 48          	add    rax,0x48
  68f228:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f22b:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f22f:	48 8d 4a 50          	lea    rcx,[rdx+0x50]
  68f233:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f237:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f23a:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f23d:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f243:	49 89 c8             	mov    r8,rcx
  68f246:	b9 00 00 00 00       	mov    ecx,0x0
  68f24b:	48 8d 15 70 1d d2 00 	lea    rdx,[rip+0xd21d70]        # 13b0fc2
  68f252:	48 89 df             	mov    rdi,rbx
  68f255:	ff d0                	call   rax
  68f257:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f25b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f25e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f261:	48 83 c0 48          	add    rax,0x48
  68f265:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f268:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f26c:	48 8d 4a 54          	lea    rcx,[rdx+0x54]
  68f270:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f274:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f277:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f27a:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f280:	49 89 c8             	mov    r8,rcx
  68f283:	b9 00 00 00 00       	mov    ecx,0x0
  68f288:	48 8d 15 3f 1d d2 00 	lea    rdx,[rip+0xd21d3f]        # 13b0fce
  68f28f:	48 89 df             	mov    rdi,rbx
  68f292:	ff d0                	call   rax
  68f294:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f298:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f29b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f29e:	48 83 c0 48          	add    rax,0x48
  68f2a2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  68f2a5:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  68f2a9:	48 8d 4a 58          	lea    rcx,[rdx+0x58]
  68f2ad:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  68f2b1:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  68f2b4:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  68f2b7:	41 b9 01 00 00 00    	mov    r9d,0x1
  68f2bd:	49 89 c8             	mov    r8,rcx
  68f2c0:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  68f2c5:	48 8d 15 0b 1d d2 00 	lea    rdx,[rip+0xd21d0b]        # 13b0fd7
  68f2cc:	48 89 df             	mov    rdi,rbx
  68f2cf:	ff d0                	call   rax
  68f2d1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f2d5:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  68f2d8:	8d 50 01             	lea    edx,[rax+0x1]
  68f2db:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f2df:	89 50 44             	mov    DWORD PTR [rax+0x44],edx
  68f2e2:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  68f2e6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  68f2ea:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  68f2ed:	83 c0 02             	add    eax,0x2
  68f2f0:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  68f2f3:	0f 9f c0             	setg   al
  68f2f6:	84 c0                	test   al,al
  68f2f8:	0f 85 4d fb ff ff    	jne    68ee4b
  68f2fe:	b8 01 00 00 00       	mov    eax,0x1
  68f303:	48 83 c4 38          	add    rsp,0x38
  68f307:	5b                   	pop    rbx
  68f308:	41 5c                	pop    r12
  68f30a:	41 5d                	pop    r13
  68f30c:	c9                   	leave
  68f30d:	c3                   	ret
