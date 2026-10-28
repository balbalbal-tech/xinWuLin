
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005a8f9c:
  5a8f9c:	55                   	push   rbp
  5a8f9d:	48 89 e5             	mov    rbp,rsp
  5a8fa0:	41 54                	push   r12
  5a8fa2:	53                   	push   rbx
  5a8fa3:	48 83 ec 10          	sub    rsp,0x10
  5a8fa7:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5a8fab:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a8faf:	48 89 c7             	mov    rdi,rax
  5a8fb2:	e8 41 6a 05 00       	call   5ff9f8
  5a8fb7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a8fbb:	48 8b 15 1e 31 8e 01 	mov    rdx,QWORD PTR [rip+0x18e311e]        # 1e8c0e0
  5a8fc2:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  5a8fc6:	48 89 10             	mov    QWORD PTR [rax],rdx
  5a8fc9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a8fcd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a8fd3:	48 89 c7             	mov    rdi,rax
  5a8fd6:	e8 61 d3 05 00       	call   60633c
  5a8fdb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a8fdf:	48 05 f8 0e 00 00    	add    rax,0xef8
  5a8fe5:	48 89 c7             	mov    rdi,rax
  5a8fe8:	e8 33 1f fe ff       	call   58af20
  5a8fed:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a8ff1:	48 05 58 10 00 00    	add    rax,0x1058
  5a8ff7:	48 89 c7             	mov    rdi,rax
  5a8ffa:	e8 31 78 04 00       	call   5f0830
  5a8fff:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9003:	48 05 28 12 00 00    	add    rax,0x1228
  5a9009:	48 89 c7             	mov    rdi,rax
  5a900c:	e8 09 c0 f4 ff       	call   4f501a
  5a9011:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9015:	48 05 40 12 00 00    	add    rax,0x1240
  5a901b:	48 89 c7             	mov    rdi,rax
  5a901e:	e8 e1 78 03 00       	call   5e0904
  5a9023:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9027:	48 05 88 13 00 00    	add    rax,0x1388
  5a902d:	48 89 c7             	mov    rdi,rax
  5a9030:	e8 89 eb 02 00       	call   5d7bbe
  5a9035:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9039:	48 05 4c 14 00 00    	add    rax,0x144c
  5a903f:	48 89 c7             	mov    rdi,rax
  5a9042:	e8 a1 19 03 00       	call   5da9e8
  5a9047:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a904b:	48 05 d8 14 00 00    	add    rax,0x14d8
  5a9051:	48 89 c7             	mov    rdi,rax
  5a9054:	e8 ff 99 10 00       	call   6b2a58
  5a9059:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a905d:	48 05 28 19 00 00    	add    rax,0x1928
  5a9063:	48 89 c7             	mov    rdi,rax
  5a9066:	e8 8d 8d 71 00       	call   cc1df8
  5a906b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a906f:	48 c7 80 28 1a 00 00 	mov    QWORD PTR [rax+0x1a28],0x0
  5a9076:	00 00 00 00 
  5a907a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a907e:	48 89 c7             	mov    rdi,rax
  5a9081:	e8 06 09 00 00       	call   5a998c
  5a9086:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a908a:	c7 80 c8 14 00 00 00 	mov    DWORD PTR [rax+0x14c8],0x0
  5a9091:	00 00 00 
  5a9094:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9098:	48 8d 90 f8 0e 00 00 	lea    rdx,[rax+0xef8]
  5a909f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a90a3:	48 89 c6             	mov    rsi,rax
  5a90a6:	48 89 d7             	mov    rdi,rdx
  5a90a9:	e8 92 1f fe ff       	call   58b040
  5a90ae:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a90b2:	48 8d 90 40 12 00 00 	lea    rdx,[rax+0x1240]
  5a90b9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a90bd:	48 89 c6             	mov    rsi,rax
  5a90c0:	48 89 d7             	mov    rdi,rdx
  5a90c3:	e8 8e 86 03 00       	call   5e1756
  5a90c8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a90cc:	c6 80 74 01 00 00 00 	mov    BYTE PTR [rax+0x174],0x0
  5a90d3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a90d7:	c7 80 64 01 00 00 00 	mov    DWORD PTR [rax+0x164],0x0
  5a90de:	00 00 00 
  5a90e1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a90e5:	c7 80 68 01 00 00 00 	mov    DWORD PTR [rax+0x168],0x0
  5a90ec:	00 00 00 
  5a90ef:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a90f3:	c6 80 25 19 00 00 00 	mov    BYTE PTR [rax+0x1925],0x0
  5a90fa:	48 83 c4 10          	add    rsp,0x10
  5a90fe:	5b                   	pop    rbx
  5a90ff:	41 5c                	pop    r12
  5a9101:	c9                   	leave
  5a9102:	c3                   	ret
  5a9103:	89 d3                	mov    ebx,edx
  5a9105:	49 89 c4             	mov    r12,rax
  5a9108:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a910c:	48 05 28 19 00 00    	add    rax,0x1928
  5a9112:	48 89 c7             	mov    rdi,rax
  5a9115:	e8 fe 8d 71 00       	call   cc1f18
  5a911a:	4c 89 e0             	mov    rax,r12
  5a911d:	48 63 d3             	movsxd rdx,ebx
  5a9120:	eb 00                	jmp    5a9122
  5a9122:	89 d3                	mov    ebx,edx
  5a9124:	49 89 c4             	mov    r12,rax
  5a9127:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a912b:	48 05 d8 14 00 00    	add    rax,0x14d8
  5a9131:	48 89 c7             	mov    rdi,rax
  5a9134:	e8 0d 9b 10 00       	call   6b2c46
  5a9139:	4c 89 e0             	mov    rax,r12
  5a913c:	48 63 d3             	movsxd rdx,ebx
  5a913f:	eb 00                	jmp    5a9141
  5a9141:	89 d3                	mov    ebx,edx
  5a9143:	49 89 c4             	mov    r12,rax
  5a9146:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a914a:	48 05 4c 14 00 00    	add    rax,0x144c
  5a9150:	48 89 c7             	mov    rdi,rax
  5a9153:	e8 aa 18 03 00       	call   5daa02
  5a9158:	4c 89 e0             	mov    rax,r12
  5a915b:	48 63 d3             	movsxd rdx,ebx
  5a915e:	eb 00                	jmp    5a9160
  5a9160:	89 d3                	mov    ebx,edx
  5a9162:	49 89 c4             	mov    r12,rax
  5a9165:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9169:	48 05 40 12 00 00    	add    rax,0x1240
  5a916f:	48 89 c7             	mov    rdi,rax
  5a9172:	e8 33 78 03 00       	call   5e09aa
  5a9177:	4c 89 e0             	mov    rax,r12
  5a917a:	48 63 d3             	movsxd rdx,ebx
  5a917d:	eb 00                	jmp    5a917f
  5a917f:	89 d3                	mov    ebx,edx
  5a9181:	49 89 c4             	mov    r12,rax
  5a9184:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9188:	48 05 28 12 00 00    	add    rax,0x1228
  5a918e:	48 89 c7             	mov    rdi,rax
  5a9191:	e8 d6 22 f1 ff       	call   4bb46c
  5a9196:	4c 89 e0             	mov    rax,r12
  5a9199:	48 63 d3             	movsxd rdx,ebx
  5a919c:	eb 00                	jmp    5a919e
  5a919e:	89 d3                	mov    ebx,edx
  5a91a0:	49 89 c4             	mov    r12,rax
  5a91a3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a91a7:	48 05 f8 0e 00 00    	add    rax,0xef8
  5a91ad:	48 89 c7             	mov    rdi,rax
  5a91b0:	e8 a5 e9 02 00       	call   5d7b5a
  5a91b5:	4c 89 e0             	mov    rax,r12
  5a91b8:	48 63 d3             	movsxd rdx,ebx
  5a91bb:	eb 00                	jmp    5a91bd
  5a91bd:	89 d3                	mov    ebx,edx
  5a91bf:	49 89 c4             	mov    r12,rax
  5a91c2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a91c6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a91cc:	48 89 c7             	mov    rdi,rax
  5a91cf:	e8 80 d6 05 00       	call   606854
  5a91d4:	4c 89 e0             	mov    rax,r12
  5a91d7:	48 63 d3             	movsxd rdx,ebx
  5a91da:	eb 00                	jmp    5a91dc
  5a91dc:	89 d3                	mov    ebx,edx
  5a91de:	49 89 c4             	mov    r12,rax
  5a91e1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a91e5:	48 89 c7             	mov    rdi,rax
  5a91e8:	e8 af 68 05 00       	call   5ffa9c
  5a91ed:	4c 89 e0             	mov    rax,r12
  5a91f0:	48 63 d3             	movsxd rdx,ebx
  5a91f3:	48 89 c7             	mov    rdi,rax
  5a91f6:	e8 2d 26 ea ff       	call   44b828
