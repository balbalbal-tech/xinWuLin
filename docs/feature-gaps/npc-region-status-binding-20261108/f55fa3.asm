  f55fa3:	55                   	push   rbp
  f55fa4:	48 89 e5             	mov    rbp,rsp
  f55fa7:	48 83 ec 20          	sub    rsp,0x20
  f55fab:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f55faf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f55fb3:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f55fb6:	3c 5c                	cmp    al,0x5c
  f55fb8:	74 0b                	je     f55fc5
  f55fba:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f55fbe:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f55fc1:	3c 2f                	cmp    al,0x2f
  f55fc3:	75 19                	jne    f55fde
  f55fc5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f55fc9:	48 83 c0 01          	add    rax,0x1
  f55fcd:	48 89 c6             	mov    rsi,rax
  f55fd0:	48 8d 3d 69 6c f4 00 	lea    rdi,[rip+0xf46c69]        # 1e9cc40
  f55fd7:	e8 0c 54 4f ff       	call   44b3e8
  f55fdc:	eb 13                	jmp    f55ff1
  f55fde:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f55fe2:	48 89 c6             	mov    rsi,rax
  f55fe5:	48 8d 3d 54 6c f4 00 	lea    rdi,[rip+0xf46c54]        # 1e9cc40
  f55fec:	e8 f7 53 4f ff       	call   44b3e8
  f55ff1:	48 8d 3d 48 6c f4 00 	lea    rdi,[rip+0xf46c48]        # 1e9cc40
  f55ff8:	e8 db 53 4f ff       	call   44b3d8
  f55ffd:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f56000:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  f56004:	7e 55                	jle    f5605b
  f56006:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56009:	83 e8 01             	sub    eax,0x1
  f5600c:	48 63 d0             	movsxd rdx,eax
  f5600f:	48 8d 05 2a 6c f4 00 	lea    rax,[rip+0xf46c2a]        # 1e9cc40
  f56016:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  f5601a:	3c 5c                	cmp    al,0x5c
  f5601c:	74 3d                	je     f5605b
  f5601e:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56021:	83 e8 01             	sub    eax,0x1
  f56024:	48 63 d0             	movsxd rdx,eax
  f56027:	48 8d 05 12 6c f4 00 	lea    rax,[rip+0xf46c12]        # 1e9cc40
  f5602e:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  f56032:	3c 2f                	cmp    al,0x2f
  f56034:	74 25                	je     f5605b
  f56036:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56039:	48 63 d0             	movsxd rdx,eax
  f5603c:	48 8d 05 fd 6b f4 00 	lea    rax,[rip+0xf46bfd]        # 1e9cc40
  f56043:	c6 04 02 2f          	mov    BYTE PTR [rdx+rax*1],0x2f
  f56047:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f5604a:	83 c0 01             	add    eax,0x1
  f5604d:	48 63 d0             	movsxd rdx,eax
  f56050:	48 8d 05 e9 6b f4 00 	lea    rax,[rip+0xf46be9]        # 1e9cc40
  f56057:	c6 04 02 00          	mov    BYTE PTR [rdx+rax*1],0x0
  f5605b:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f5605e:	83 c0 01             	add    eax,0x1
  f56061:	89 c6                	mov    esi,eax
  f56063:	48 8d 3d d6 6b f4 00 	lea    rdi,[rip+0xf46bd6]        # 1e9cc40
  f5606a:	e8 15 fe ff ff       	call   f55e84
  f5606f:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f56076:	eb 2a                	jmp    f560a2
  f56078:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f5607b:	48 63 d0             	movsxd rdx,eax
  f5607e:	48 8d 05 bb 6b f4 00 	lea    rax,[rip+0xf46bbb]        # 1e9cc40
  f56085:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  f56089:	3c 5c                	cmp    al,0x5c
  f5608b:	75 11                	jne    f5609e
  f5608d:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56090:	48 63 d0             	movsxd rdx,eax
  f56093:	48 8d 05 a6 6b f4 00 	lea    rax,[rip+0xf46ba6]        # 1e9cc40
  f5609a:	c6 04 02 2f          	mov    BYTE PTR [rdx+rax*1],0x2f
  f5609e:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f560a2:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f560a5:	48 63 d0             	movsxd rdx,eax
  f560a8:	48 8d 05 91 6b f4 00 	lea    rax,[rip+0xf46b91]        # 1e9cc40
  f560af:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  f560b3:	84 c0                	test   al,al
  f560b5:	0f 95 c0             	setne  al
  f560b8:	84 c0                	test   al,al
  f560ba:	75 bc                	jne    f56078
  f560bc:	c9                   	leave
  f560bd:	c3                   	ret
